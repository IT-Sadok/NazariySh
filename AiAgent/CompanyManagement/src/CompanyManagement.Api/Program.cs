using System.Text.Json.Serialization;
using CompanyManagement.Api.ExceptionHandling;
using CompanyManagement.Application;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services
    .AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApplicationExceptionHandler>();

builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dataService = scope.ServiceProvider.GetRequiredService<IDemoDataService>();
    await dataService.InitializeAsync(app.Lifetime.ApplicationStopping);
}

app.UseExceptionHandler();

app.MapOpenApi();
app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "Company Management API (mock)"));

app.MapControllers();

app.Run();
