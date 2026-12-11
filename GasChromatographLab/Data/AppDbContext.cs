using GasChromatographLab.Models;
using Microsoft.EntityFrameworkCore;

namespace GasChromatographLab.Data;

public class AppDbContext : DbContext
{
    public DbSet<GasStation> GasStations { get; set; } = null!;
    public DbSet<Chromatograph> Chromatographs { get; set; } = null!;
    public DbSet<GasAnalysis> GasAnalyses { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=gaschromatograph.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<GasStation>().Property(s => s.Name).HasMaxLength(100).IsRequired();
        modelBuilder.Entity<Chromatograph>().Property(c => c.SerialNumber).HasMaxLength(50).IsRequired();
        modelBuilder.Entity<Chromatograph>().HasIndex(c => c.SerialNumber).IsUnique();
    }
}
