using FreelancePlatform.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FreelancePlatform.Data;

public class AppDbContext : IdentityDbContext<User>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Project> Projects { get; set; }
    public DbSet<Proposal> Proposals { get; set; }
    public DbSet<Review> Reviews { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Project -> Client (restrict delete to avoid cascade cycles)
        builder.Entity<Project>()
            .HasOne(p => p.Client)
            .WithMany(u => u.PostedProjects)
            .HasForeignKey(p => p.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        // Proposal -> Project (cascade delete when project removed)
        builder.Entity<Proposal>()
            .HasOne(p => p.Project)
            .WithMany(pr => pr.Proposals)
            .HasForeignKey(p => p.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        // Proposal -> Freelancer (restrict)
        builder.Entity<Proposal>()
            .HasOne(p => p.Freelancer)
            .WithMany(u => u.Proposals)
            .HasForeignKey(p => p.FreelancerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Review -> Project / Reviewer / Reviewee (restrict to avoid multiple cascade paths)
        builder.Entity<Review>()
            .HasOne(r => r.Project)
            .WithMany()
            .HasForeignKey(r => r.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Review>()
            .HasOne(r => r.Reviewer)
            .WithMany()
            .HasForeignKey(r => r.ReviewerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Review>()
            .HasOne(r => r.Reviewee)
            .WithMany()
            .HasForeignKey(r => r.RevieweeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Decimal precision for budget/amount
        builder.Entity<Project>()
            .Property(p => p.BudgetMin).HasColumnType("decimal(18,2)");
        builder.Entity<Project>()
            .Property(p => p.BudgetMax).HasColumnType("decimal(18,2)");
        builder.Entity<Proposal>()
            .Property(p => p.Amount).HasColumnType("decimal(18,2)");
    }
}