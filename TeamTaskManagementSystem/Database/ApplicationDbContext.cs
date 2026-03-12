using Microsoft.EntityFrameworkCore;
using TeamTaskManagementSystem.Domain.Entities;
namespace TeamTaskManagementSystem.Data;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
    public DbSet<Task> Tasks { get; set; }
    public DbSet<ApplicationUser> Users { get; set; }
    public DbSet<Team> Teams { get; set; }
    public DbSet<UserTeam> UserTeams { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserTeam>()
            .HasKey(x => new { x.UserId, x.TeamId });

        modelBuilder.Entity<UserTeam>()
            .HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId);

        modelBuilder.Entity<UserTeam>()
            .HasOne(x => x.Team)
            .WithMany(x => x.UserTeams)
            .HasForeignKey(x => x.TeamId);
    }
}