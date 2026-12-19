using System.Security.Claims;
using FreelancePlatform.Data;
using FreelancePlatform.Dtos;
using FreelancePlatform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FreelancePlatform.Controllers;

[ApiController]
[Route("api/projects/{projectId}/[controller]")]
public class ProposalsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProposalsController(AppDbContext db) => _db = db;

    [HttpPost]
    [Authorize(Policy = "FreelancerOnly")]
    public async Task<IActionResult> Submit(int projectId, CreateProposalDto dto)
    {
        var project = await _db.Projects.FindAsync(projectId);
        if (project == null) return NotFound();
        if (project.Status != "Open") return BadRequest("Project is not open for proposals.");

        var freelancerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // Prevent duplicate proposal by same freelancer
        var exists = await _db.Proposals.AnyAsync(p => p.ProjectId == projectId && p.FreelancerId == freelancerId);
        if (exists) return BadRequest("You already submitted a proposal for this project.");

        var proposal = new Proposal
        {
            ProjectId = projectId,
            FreelancerId = freelancerId,
            Amount = dto.Amount,
            CoverNote = dto.CoverNote,
            Status = "Pending"
        };

        _db.Proposals.Add(proposal);
        await _db.SaveChangesAsync();

        return Ok(new { message = "Proposal submitted", id = proposal.Id });
    }

    [HttpPost("{proposalId}/accept")]
    [Authorize(Policy = "ClientOnly")]
    public async Task<IActionResult> Accept(int projectId, int proposalId)
    {
        var clientId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var project = await _db.Projects.FindAsync(projectId);
        if (project == null) return NotFound();
        if (project.ClientId != clientId) return Forbid();

        var proposal = await _db.Proposals.FindAsync(proposalId);
        if (proposal == null || proposal.ProjectId != projectId) return NotFound();

        proposal.Status = "Accepted";
        project.Status = "InProgress";

        // Reject all other proposals
        var others = await _db.Proposals
            .Where(p => p.ProjectId == projectId && p.Id != proposalId)
            .ToListAsync();
        foreach (var o in others) o.Status = "Rejected";

        await _db.SaveChangesAsync();
        return Ok(new { message = "Proposal accepted" });
    }

    // Absolute route so it bypasses the controller's api/projects/{projectId} prefix
    [HttpGet("/api/proposals/mine")]
    [Authorize(Policy = "FreelancerOnly")]
    public async Task<IActionResult> GetMine()
    {
        var freelancerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var proposals = await _db.Proposals
            .Include(p => p.Project)
            .Where(p => p.FreelancerId == freelancerId)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new
            {
                p.Id,
                p.ProjectId,
                ProjectTitle = p.Project.Title,
                ProjectStatus = p.Project.Status,
                p.Amount,
                p.CoverNote,
                p.Status,
                p.CreatedAt
            })
            .ToListAsync();

        return Ok(proposals);
    }
}