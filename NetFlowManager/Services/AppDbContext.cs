using Microsoft.EntityFrameworkCore;
using NetFlowManager.Models;

namespace NetFlowManager.Services;

/// <summary>
/// Contexte de base de données Entity Framework
/// </summary>
public class AppDbContext : DbContext
{
    public DbSet<ApplicationRule> ApplicationRules { get; set; } = null!;
    public DbSet<NetworkProfile> Profiles { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var appDataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "NetFlowManager"
        );

        Directory.CreateDirectory(appDataPath);

        var dbPath = Path.Combine(appDataPath, "netflowmanager.db");
        optionsBuilder.UseSqlite($"Data Source={dbPath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuration de ApplicationRule
        modelBuilder.Entity<ApplicationRule>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.ExecutablePath).IsUnique();
            entity.Property(e => e.Name).IsRequired();
            entity.Property(e => e.ExecutablePath).IsRequired();
        });

        // Configuration de NetworkProfile
        modelBuilder.Entity<NetworkProfile>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Name).IsUnique();
            entity.Property(e => e.Name).IsRequired();
            
            // Relation entre Profile et Rules
            entity.HasMany(p => p.Rules)
                  .WithOne()
                  .HasForeignKey(r => r.ProfileName)
                  .HasPrincipalKey(p => p.Name)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }

    /// <summary>
    /// Initialise la base de données avec les migrations
    /// </summary>
    public async Task InitializeDatabase()
    {
        await Database.EnsureCreatedAsync();
    }
}
