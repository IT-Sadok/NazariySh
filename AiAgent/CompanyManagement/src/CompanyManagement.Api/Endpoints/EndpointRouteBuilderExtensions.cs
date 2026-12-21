namespace CompanyManagement.Api.Endpoints;

public static class EndpointRouteBuilderExtensions
{
    private const string ApiRoutePrefix = "api";

    public static void MapApiEndpoints(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup(ApiRoutePrefix);

        api.MapGet("ping", () => TypedResults.Ok("pong"));

        api.MapAuthEndpoints();
    }
}
