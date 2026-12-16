using System.Security.Claims;
using FreelancePlatform.Data;
using FreelancePlatform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FreelancePlatform.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReviewsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ReviewsController(AppDbContext db) => _db = db;

    public class CreateReviewDto
    {
        public int ProjectId { get; set; }
        public string RevieweeId { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Range(1, 5)]
        public int Rating { get; set; }

        [System.ComponentModel.DataAnnotations.StringLength(1000)]
        public string Comment { get; set; } = string.Empty;
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create(CreateReviewDto dto)
    {
        var project = await _db.Projects
            .Include(p => p.Proposals)
            .FirstOrDefaultAsync(p => p.Id == dto.ProjectId);

        if (project == null) return NotFound("Project not found.");
        if (project.Status != "Completed")
            return BadRequest("You can only review after the project is completed.");

        var reviewerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // Determine the two participants: the Client and the accepted Freelancer
        var acceptedProposal = project.Proposals.FirstOrDefault(p => p.Status == "Accepted");
        if (acceptedProposal == null)
            return BadRequest("No accepted proposal for this project.");

        var clientId = project.ClientId;
        var freelancerId = acceptedProposal.FreelancerId;

        // Reviewer must be one of the two participants
        if (reviewerId != clientId && reviewerId != freelancerId)
            return Forbid();

        // Reviewee must be the *other* participant
        var expectedReviewee = reviewerId == clientId ? freelancerId : clientId;
        if (dto.RevieweeId != expectedReviewee)
            return BadRequest("You can only review the other party of this project.");

        // Prevent duplicate review of the same project by the same reviewer
        var alreadyReviewed = await _db.Reviews.AnyAsync(r =>
            r.ProjectId == dto.ProjectId && r.ReviewerId == reviewerId);
        if (alreadyReviewed)
            return BadRequest("You have already reviewed this project.");

        var review = new Review
        {
            ProjectId = dto.ProjectId,
            ReviewerId = reviewerId,
            RevieweeId = dto.RevieweeId,
            Rating = dto.Rating,
            Comment = dto.Comment
        };

        _db.Reviews.Add(review);
        await _db.SaveChangesAsync();

        return Ok(new { message = "Review submitted", id = review.Id });
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetForUser(string userId)
    {
        var reviews = await _db.Reviews
            .Where(r => r.RevieweeId == userId)
            .Select(r => new { r.Id, r.ProjectId, r.Rating, r.Comment, r.CreatedAt })
            .ToListAsync();

        return Ok(reviews);
    }
}