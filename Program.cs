using System.Net;

var builder = WebApplication.CreateBuilder(args);

// Add YARP reverse proxy
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

// Add CORS for local development
builder.Services.AddCors(options =>
{
    options.AddPolicy("LocalDevelopment", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

var app = builder.Build();

// Enable CORS
app.UseCors("LocalDevelopment");

// Add request logging
app.Use(async (context, next) =>
{
    var remoteServer = app.Configuration["ReverseProxy:Clusters:remote-server:Destinations:destination1:Address"];
    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {context.Request.Method} {context.Request.Path} -> {remoteServer}{context.Request.Path}");

    await next();

    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Response: {context.Response.StatusCode}");
});

// Map the reverse proxy
app.MapReverseProxy();

// Add health check endpoint
app.MapGet("/health", () => "Local Dev Proxy is running!");

// Display startup information
var remoteServer = app.Configuration["ReverseProxy:Clusters:remote-server:Destinations:destination1:Address"];
var localPort = app.Configuration["LocalPort"] ?? "5000";

Console.WriteLine("🚀 Local Development Proxy Started!");
Console.WriteLine($"📡 Forwarding requests to: {remoteServer}");
Console.WriteLine($"🌐 Frontend should use: http://localhost:{localPort}");
Console.WriteLine($"💡 Health check: http://localhost:{localPort}/health");
Console.WriteLine("Press Ctrl+C to stop");

app.Run($"http://localhost:{localPort}");
