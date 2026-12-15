using BudgetAgent.McpServer;
using BudgetAgent.McpServer.Interfaces;
using BudgetAgent.McpServer.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUserContext, UserContext>();

builder.Services.AddApplication(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);

// Add the MCP services: the transport to use (http) and the tools to register.
builder.Services
    .AddMcpServer()
    .WithHttpTransport(o =>
    {
        // Stateless mode is recommended for servers that don't need
        // server-to-client requests like sampling or elicitation.
        // See https://csharp.sdk.modelcontextprotocol.io/concepts/transports/transports.html for details.
        o.Stateless = true;
    })
    .WithToolsFromAssembly();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapMcp("/mcp");
app.MapGet("/", () => "Budget agent MCP server. Endpoint: /mcp");

app.Run();
