using Microsoft.AspNetCore.Identity;

namespace FreelancePlatform.Models;

public class User : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
    public string Headline { get; set; } = string.Empty; // e.g. "Full-stack .NET developer"
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<Project> PostedProjects { get; set; } = new List<Project>();
    public ICollection<Proposal> Proposals { get; set; } = new List<Proposal>();
}