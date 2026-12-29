using System.Text.Json.Serialization;
using BudgetAgent.Api.Endpoints;
using BudgetAgent.Api.ExceptionHandling;
using BudgetAgent.Api.Services;
using BudgetAgent.Application;
using BudgetAgent.Application.Common;
using BudgetAgent.Infrastructure;
using CompanyManagement.Common.Auth;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build());

builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<IAccessTokenProvider, AccessTokenProvider>();

builder.Services.AddApplication(builder.Configuration);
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

app.UseExceptionHandler();
app.UseHttpsRedirection();

app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "Budget Agent API"));

app.UseAuthentication();
app.UseAuthorization();

app.MapOpenApi()
    .AllowAnonymous();

app.MapApiEndpoints();

app.Run();
