using System.ComponentModel.DataAnnotations;

namespace FreelancePlatform.Dtos;

public class CreateProjectDto
{
    [Required, StringLength(200, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(5000)]
    public string Description { get; set; } = string.Empty;

    [Range(1, 1_000_000)]
    public decimal BudgetMin { get; set; }

    [Range(1, 1_000_000)]
    public decimal BudgetMax { get; set; }

    [Required]
    public DateTime Deadline { get; set; }
}

public class ProjectResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal BudgetMin { get; set; }
    public decimal BudgetMax { get; set; }
    public DateTime Deadline { get; set; }
    public string Status { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;

    // Filled once a proposal is accepted (null while the project is Open)
    public string? AcceptedFreelancerId { get; set; }
    public string? AcceptedFreelancerName { get; set; }
}

public class CreateProposalDto
{
    [Range(1, 1_000_000)]
    public decimal Amount { get; set; }

    [Required, StringLength(2000)]
    public string CoverNote { get; set; } = string.Empty;
}

public class ProposalResponseDto
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string FreelancerId { get; set; } = string.Empty;
    public string FreelancerName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string CoverNote { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}