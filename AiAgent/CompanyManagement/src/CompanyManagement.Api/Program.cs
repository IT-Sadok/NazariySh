using System.Text.Json.Serialization;
using CompanyManagement.Api.Endpoints;
using CompanyManagement.Api.ExceptionHandling;
using CompanyManagement.Api.Services;
using CompanyManagement.Application;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Common.Auth;
using CompanyManagement.Infrastructure;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddUserContext();
builder.Services.AddScoped<ICookieService, CookieService>();

builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build());

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddValidation();
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = true);

builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
{
    context.ProblemDetails.Instance ??= context.HttpContext.Request.Path;
});
builder.Services.AddExceptionHandler<ValidationExceptionHandler>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<IDatabaseSeeder>();
    await seeder.InitializeAsync(app.Lifetime.ApplicationStopping);
}

app.UseExceptionHandler();
app.UseHttpsRedirection();

app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "Company Management API (mock)"));

app.UseAuthentication();
app.UseAuthorization();

app.MapOpenApi()
    .AllowAnonymous();

app.MapApiEndpoints();

app.Run();
