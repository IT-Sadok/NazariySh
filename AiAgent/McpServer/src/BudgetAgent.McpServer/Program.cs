using CompanyManagement.Common.Auth;
using CompanyManagement.Common.Messaging;
using CompanyManagement.Common.Time;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddAuthorization();

builder.Services.AddSingleton<ITimeProvider, SystemTimeProvider>();
builder.Services.AddMessaging(typeof(Program).Assembly);

builder.Services
    .AddMcpServer()
    .WithHttpTransport(options =>
    {
        // No server-to-client requests (sampling, elicitation) are needed, so no session state is kept.
        options.Stateless = true;
    })
    .WithToolsFromAssembly();

var app = builder.Build();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapMcp("/mcp")
    .RequireAuthorization();

app.MapGet("/", () => "Budget agent MCP server. Endpoint: /mcp");

app.Run();
