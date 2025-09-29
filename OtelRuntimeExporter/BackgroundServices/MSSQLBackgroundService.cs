using Microsoft.EntityFrameworkCore;
using OtelRuntimeExporter.Models;

namespace OtelRuntimeExporter.BackgroundServices;

public class SampleBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;

    public SampleBackgroundService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                    var sample = new SampleData
                    {
                        Text = "Random text " + Guid.NewGuid(),
                        CreatedAt = DateTime.UtcNow
                    };
                    db.Samples.Add(sample);
                    await db.SaveChangesAsync(stoppingToken);

                    var allData = await db.Samples.OrderByDescending(s => s.Id).Take(5).ToListAsync(stoppingToken);
                    Console.WriteLine($"Fetched {allData.Count} items. Latest: {allData.FirstOrDefault()?.Text}");

                    var random = new Random();
                    int delayMs = random.Next(1, 10);

                    await db.Database.ExecuteSqlRawAsync($"WAITFOR DELAY '00:00:{delayMs:D2}'", cancellationToken: stoppingToken);

                
                    await Task.Delay(10000, stoppingToken);
                }
            }
            catch (Exception e)
            {
            }
        }
    }
}