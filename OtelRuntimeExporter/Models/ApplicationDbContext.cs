using Microsoft.EntityFrameworkCore;
using System;


namespace OtelRuntimeExporter.Models;

public class SampleData
{
    public int Id { get; set; }
    public string Text { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ApplicationDbContext : DbContext
{
    public DbSet<SampleData> Samples { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=localhost,1433;Database=MyApp;User Id=sa;Password=MyStrongP@ssw0rd1;TrustServerCertificate=True;");
    }
}