using FreelancePlatform.Data;
using FreelancePlatform.Dtos;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FreelancePlatform.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly UserManager<Models.User> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UsersController(AppDbContext db, UserManager<Models.User> userManager, RoleManager<IdentityRole> roleManager)
    {
        _db = db;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProfile(string id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? "Client";

        var ratings = await _db.Reviews
            .Where(r => r.RevieweeId == id)
            .Select(r => r.Rating)
            .ToListAsync();

        var profile = new UserProfileDto
        {
            Id = user.Id,
            DisplayName = user.DisplayName,
            Headline = user.Headline,
            Role = role,
            ReviewCount = ratings.Count,
            AverageRating = ratings.Count == 0 ? 0 : Math.Round(ratings.Average(), 2)
        };

        return Ok(profile);
    }
}