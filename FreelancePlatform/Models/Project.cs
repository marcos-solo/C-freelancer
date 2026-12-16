namespace FreelancePlatform.Models;

public class Project
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal BudgetMin { get; set; }
    public decimal BudgetMax { get; set; }
    public DateTime Deadline { get; set; }
    public string Status { get; set; } = "Open"; // Open / InProgress / Completed / Cancelled
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Foreign key to Client (User)
    public string ClientId { get; set; } = string.Empty;
    public User Client { get; set; } = null!;

    public ICollection<Proposal> Proposals { get; set; } = new List<Proposal>();
}