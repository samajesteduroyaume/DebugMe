using DebugMe.Core.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DebugMe.Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<BugReport> BugReports { get; set; }
    public DbSet<Team> Teams { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<BugReport>()
            .HasKey(b => b.Id);

        modelBuilder.Entity<BugReport>()
            .Property(b => b.Title)
            .IsRequired()
            .HasMaxLength(200);

        modelBuilder.Entity<BugReport>()
            .Property(b => b.Description)
            .IsRequired();
            
        modelBuilder.Entity<BugReport>()
            .HasIndex(b => b.Status);
            
        modelBuilder.Entity<BugReport>()
            .HasIndex(b => b.Severity);
            
        modelBuilder.Entity<BugReport>()
            .HasIndex(b => b.CreatedAt);

        modelBuilder.Entity<Team>()
            .HasKey(t => t.Id);

        modelBuilder.Entity<Team>()
            .Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(100);

        // Relations
        modelBuilder.Entity<ApplicationUser>()
            .HasOne(u => u.Team)
            .WithMany(t => t.Members)
            .HasForeignKey(u => u.TeamId);
    }
}
