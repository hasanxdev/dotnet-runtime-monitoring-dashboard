using Grpc.Net.Client;
using GrpcDemo;
using OtelRuntimeExporter.Protos;

namespace OtelRuntimeExporter.BackgroundServices;

public class GrpcBackgroundService  : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var channel = GrpcChannel.ForAddress("http://localhost:5038");
        var client = new SampleGrpcService.SampleGrpcServiceClient(channel);

        int counter = 0;

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var reply = await client.SayHelloAsync(new HelloRequest
                {
                    Name = $"BackgroundJob-{counter}"
                }, cancellationToken: stoppingToken);

                Console.WriteLine(reply.Message);
                counter++;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error calling gRPC: {ex.Message}");
            }

            await Task.Delay(1000, stoppingToken);
        }
    }
}