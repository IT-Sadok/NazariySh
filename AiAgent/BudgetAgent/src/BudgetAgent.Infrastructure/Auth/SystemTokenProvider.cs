using System.Net.Http.Json;
using BudgetAgent.Application.Common;
using BudgetAgent.Infrastructure.Http;
using BudgetAgent.Infrastructure.Options;
using CompanyManagement.Common.Exceptions;
using CompanyManagement.Common.Time;
using Microsoft.Extensions.Options;

namespace BudgetAgent.Infrastructure.Auth;

internal sealed class SystemTokenProvider(
    IHttpClientFactory httpClientFactory,
    IOptions<SystemAgentOptions> options,
    ITimeProvider clock) : ISystemTokenProvider
{
    private static readonly TimeSpan RefreshMargin = TimeSpan.FromMinutes(1);

    private readonly SemaphoreSlim _gate = new(1, 1);
    private string? _token;
    private DateTimeOffset _expiresAt;

    public async Task<string> GetTokenAsync(CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);

        try
        {
            if (_token is null || clock.UtcNow >= _expiresAt - RefreshMargin)
            {
                var login = await LoginAsync(cancellationToken);
                _token = login.AccessToken;
                _expiresAt = new DateTimeOffset(DateTime.SpecifyKind(login.ExpiresAt, DateTimeKind.Utc));
            }

            return _token;
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<LoginResult> LoginAsync(CancellationToken cancellationToken)
    {
        var credentials = options.Value;

        try
        {
            using var response = await httpClientFactory.CreateClient(HttpClientNames.CompanyAuth)
                .PostAsJsonAsync("auth/login", new { credentials.Email, credentials.Password }, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new BadGatewayException($"System agent login failed with status {(int)response.StatusCode}.");
            }

            return await response.Content.ReadFromJsonAsync<LoginResult>(cancellationToken)
                ?? throw new BadGatewayException("System agent login returned an empty response.");
        }
        catch (HttpRequestException ex)
        {
            throw new BadGatewayException(ex.Message, ex);
        }
    }
}
