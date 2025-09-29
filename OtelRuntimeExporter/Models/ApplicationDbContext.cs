using Microsoft.EntityFrameworkCore;
using System;


namespace OtelRuntimeExporter.Models;

public class SampleData
{
    public int Id { get; set; }
    public string Text { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class SqliteDbContext : DbContext
{
    public DbSet<SampleData> Samples { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=sample.db");
    }
}