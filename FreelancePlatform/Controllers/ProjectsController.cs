using System.Security.Claims;
using FreelancePlatform.Data;
using FreelancePlatform.Dtos;
using FreelancePlatform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FreelancePlatform.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProjectsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var projects = await _db.Projects
            .Include(p => p.Client)
            .Include(p => p.Proposals)
                .ThenInclude(pr => pr.Freelancer)
            .Where(p => p.Status == "Open")
            .Select(p => new ProjectResponseDto
            {
                Id = p.Id,
                Title = p.Title,
                Description = p.Description,
                BudgetMin = p.BudgetMin,
                BudgetMax = p.BudgetMax,
                Deadline = p.Deadline,
                Status = p.Status,
                ClientId = p.ClientId,
                ClientName = p.Client.DisplayName,
                AcceptedFreelancerId = p.Proposals
                    .Where(pr => pr.Status == "Accepted")
                    .Select(pr => pr.FreelancerId)
                    .FirstOrDefault(),
                AcceptedFreelancerName = p.Proposals
                    .Where(pr => pr.Status == "Accepted")
                    .Select(pr => pr.Freelancer.DisplayName)
                    .FirstOrDefault()
            })
            .ToListAsync();

        return Ok(projects);
    }

    // Must be defined BEFORE GetById("{id}") so "mine" isn't captured as an id
    [HttpGet("mine")]
    [Authorize(Policy = "ClientOnly")]
    public async Task<IActionResult> GetMine()
    {
        var clientId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var projects = await _db.Projects
            .Include(p => p.Client)
            .Include(p => p.Proposals)
                .ThenInclude(pr => pr.Freelancer)
            .Where(p => p.ClientId == clientId)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new ProjectResponseDto
            {
                Id = p.Id,
                Title = p.Title,
                Description = p.Description,
                BudgetMin = p.BudgetMin,
                BudgetMax = p.BudgetMax,
                Deadline = p.Deadline,
                Status = p.Status,
                ClientId = p.ClientId,
                ClientName = p.Client.DisplayName,
                AcceptedFreelancerId = p.Proposals
                    .Where(pr => pr.Status == "Accepted")
                    .Select(pr => pr.FreelancerId)
                    .FirstOrDefault(),
                AcceptedFreelancerName = p.Proposals
                    .Where(pr => pr.Status == "Accepted")
                    .Select(pr => pr.Freelancer.DisplayName)
                    .FirstOrDefault()
            })
            .ToListAsync();

        return Ok(projects);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var p = await _db.Projects
            .Include(p => p.Client)
            .Include(p => p.Proposals)
                .ThenInclude(pr => pr.Freelancer)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (p == null) return NotFound();

        var accepted = p.Proposals.FirstOrDefault(pr => pr.Status == "Accepted");

        return Ok(new ProjectResponseDto
        {
            Id = p.Id,
            Title = p.Title,
            Description = p.Description,
            BudgetMin = p.BudgetMin,
            BudgetMax = p.BudgetMax,
            Deadline = p.Deadline,
            Status = p.Status,
            ClientId = p.ClientId,
            ClientName = p.Client.DisplayName,
            AcceptedFreelancerId = accepted?.FreelancerId,
            AcceptedFreelancerName = accepted?.Freelancer.DisplayName
        });
    }

    [HttpPost]
    [Authorize(Policy = "ClientOnly")]
    public async Task<IActionResult> Create(CreateProjectDto dto)
    {
        if (dto.BudgetMin > dto.BudgetMax)
            return BadRequest("BudgetMin must be less than or equal to BudgetMax.");

        var clientId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var project = new Project
        {
            Title = dto.Title,
            Description = dto.Description,
            BudgetMin = dto.BudgetMin,
            BudgetMax = dto.BudgetMax,
            Deadline = dto.Deadline,
            Status = "Open",
            ClientId = clientId
        };

        _db.Projects.Add(project);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = project.Id }, project);
    }

    [HttpGet("{id}/proposals")]
    [Authorize(Policy = "ClientOnly")]
    public async Task<IActionResult> GetProposals(int id)
    {
        var clientId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var project = await _db.Projects.FindAsync(id);
        if (project == null) return NotFound();
        if (project.ClientId != clientId) return Forbid();

        var proposals = await _db.Proposals
            .Include(p => p.Freelancer)
            .Where(p => p.ProjectId == id)
            .Select(p => new ProposalResponseDto
            {
                Id = p.Id,
                ProjectId = p.ProjectId,
                FreelancerId = p.FreelancerId,
                FreelancerName = p.Freelancer.DisplayName,
                Amount = p.Amount,
                CoverNote = p.CoverNote,
                Status = p.Status
            })
            .ToListAsync();

        return Ok(proposals);
    }

    [HttpPost("{id}/complete")]
    [Authorize(Policy = "ClientOnly")]
    public async Task<IActionResult> Complete(int id)
    {
        var clientId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var project = await _db.Projects.FindAsync(id);
        if (project == null) return NotFound();
        if (project.ClientId != clientId) return Forbid();
        if (project.Status != "InProgress")
            return BadRequest("Only InProgress projects can be completed.");

        project.Status = "Completed";
        await _db.SaveChangesAsync();
        return Ok(new { message = "Project completed" });
    }
}