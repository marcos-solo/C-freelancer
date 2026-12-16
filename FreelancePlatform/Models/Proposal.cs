namespace FreelancePlatform.Models;

public class Proposal
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public string CoverNote { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending"; // Pending / Accepted / Rejected
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Foreign keys
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;

    public string FreelancerId { get; set; } = string.Empty;
    public User Freelancer { get; set; } = null!;
}