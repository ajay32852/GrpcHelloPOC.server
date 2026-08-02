using Grpc.Core;
using GrpcHelloPoc.Server;
using GrpcHelloPOC.server;

namespace GrpcHelloPoc.Server.Services
{
    public class GreeterService : Greeter.GreeterBase
    {
        private readonly ILogger<GreeterService> _logger;

        public GreeterService(ILogger<GreeterService> logger)
        {
            _logger = logger;
        }

        // 1. Unary call  signature is correct
        public override Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context)
        {
            _logger.LogInformation("SayHello called with: {Name}", request.Name);

            return Task.FromResult(new HelloReply
            {
                Message = $"Hello {request.Name}!",
                Count = 1
            });
        }

        public override Task<HelloReply> SayHelloUnary(HelloRequest request, ServerCallContext context)
        {
            _logger.LogInformation("SayHello called with: {Name}", request.Name);

            return Task.FromResult(new HelloReply
            {
                Message = $"Hello Ajay  {request.Name}!",
                Count = 1
            });

        }
        public override Task<HelloReply> SayHelloUnary2(HelloRequest request, ServerCallContext context)
        {
            _logger.LogInformation("SayHello called with: {Name}", request.Name);

            return Task.FromResult(new HelloReply
            {
                Message = $"Hello Satish  {request.Name}!",
                Count = 1
            });
        }

        // 2. Server streaming  FIXED: now takes IServerStreamWriter<HelloReply>
        public override async Task SayHelloStream(
            HelloRequest request,
            IServerStreamWriter<HelloReply> responseStream,   // <-- ADD THIS PARAM
            ServerCallContext context)
        {
            for (int i = 1; i <= 5; i++)
            {
                await Task.Delay(1000); // simulate work

                await responseStream.WriteAsync(new HelloReply   // <-- write to stream
                {
                    Message = $"Hello {request.Name}! (message {i})",
                    Count = i
                });
            }
        }

        // 3. Client streaming  already correct
        public override async Task<HelloReply> SayHelloClientStream(
            IAsyncStreamReader<HelloRequest> requestStream,
            ServerCallContext context)
        {
            var names = new List<string>();

            await foreach (var request in requestStream.ReadAllAsync())
            {
                names.Add(request.Name);
            }

            return new HelloReply
            {
                Message = $"Hello to all: {string.Join(", ", names)}!",
                Count = names.Count
            };
        }
    }
}
