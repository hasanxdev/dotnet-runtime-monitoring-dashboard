using Grpc.Core;
using GrpcDemo;

namespace OtelRuntimeExporter.Protos;

public class SampleMyGrpcService : SampleGrpcService.SampleGrpcServiceBase
{
    public override Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context)
    {
        return Task.FromResult(new HelloReply
        {
            Message = $"Hello, {request.Name}! Server time: {DateTime.Now}"
        });
    }
}