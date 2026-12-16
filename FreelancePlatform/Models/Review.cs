namespace FreelancePlatform.Models;

public class Review
{
    public int Id { get; set; }
    public int Rating { get; set; } // 1-5
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;

    public string ReviewerId { get; set; } = string.Empty;
    public User Reviewer { get; set; } = null!;

    public string RevieweeId { get; set; } = string.Empty;
    public User Reviewee { get; set; } = null!;
}