using System.Text.Json.Serialization;
using BudgetAgent.McpServer.CompanyApi;
using BudgetAgent.McpServer.Interfaces;
using BudgetAgent.McpServer.Services;
using BudgetAgent.McpServer.Options;
using CompanyManagement.Common.Auth;
using CompanyManagement.Common.Time;
using BudgetAgent.McpServer.Auth;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ITimeProvider, SystemTimeProvider>();
builder.Services.AddHttpContextAccessor();

builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddAuthorization();

builder.Services.AddTransient<BearerForwardingHandler>();
builder.Services.AddHttpClient<ICompanyApiClient, CompanyApiClient>(client =>
{
    var baseUrl = builder.Configuration["Services:CompanyApi"]
        ?? throw new InvalidOperationException("Services:CompanyApi is not configured.");

    client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/api/");
}).AddHttpMessageHandler<BearerForwardingHandler>();

builder.Services.Configure<MetricsOptions>(builder.Configuration.GetSection(MetricsOptions.SectionName));

builder.Services.AddScoped<IUserContext, UserContext>();
builder.Services.AddScoped<ISnapshotService, SnapshotService>();
builder.Services.AddScoped<IBrandService, BrandService>();
builder.Services.AddScoped<IInvoiceService, InvoiceService>();
builder.Services.AddScoped<IPerformanceService, PerformanceService>();
builder.Services.AddScoped<IProposalService, ProposalService>();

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

app.UseAuthentication();
app.UseAuthorization();

app.MapMcp("/mcp").RequireAuthorization();
app.MapGet("/", () => "Budget agent MCP server. Endpoint: /mcp");

app.Run();
