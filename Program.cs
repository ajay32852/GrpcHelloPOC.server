using GrpcHelloPoc.Server.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddGrpc();
builder.Services.AddGrpcReflection(); // <-- Important for Postman

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcService<GreeterService>();
app.MapGrpcReflectionService(); // <-- Exposes reflection endpoint

app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. " +
                      "To test with Postman, use the gRPC reflection service.");

app.Run();
