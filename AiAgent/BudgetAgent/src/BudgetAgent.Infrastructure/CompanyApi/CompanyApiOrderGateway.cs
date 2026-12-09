using System.Net;
using System.Net.Http.Json;
using BudgetAgent.Application.Exceptions;
using BudgetAgent.Application.Execution;
using BudgetAgent.Infrastructure.Http;
using CompanyManagement.Common.Exceptions;

namespace BudgetAgent.Infrastructure.CompanyApi;

internal sealed class CompanyApiOrderGateway(IHttpClientFactory httpClientFactory) : ICompanyOrderGateway
{
    public Task<PlacedOrder> IncreaseCampaignBudgetAsync(
        int campaignId,
        decimal amount,
        string currency,
        string idempotencyKey,
        CancellationToken cancellationToken)
    {
        return PostAsync($"campaigns/{campaignId}/budget-increases", new { amount, currency }, idempotencyKey, cancellationToken);
    }

    public Task<PlacedOrder> OrderPlacementAsync(
        int brandId,
        int campaignId,
        int placementId,
        decimal amount,
        string currency,
        string idempotencyKey,
        CancellationToken cancellationToken)
    {
        return PostAsync("placement-orders", new { brandId, campaignId, placementId, amount, currency }, idempotencyKey, cancellationToken);
    }

    public Task<PlacedOrder> SwitchSupplierAsync(
        int brandId,
        int campaignId,
        int fromSupplierId,
        int toSupplierId,
        decimal amount,
        string currency,
        string idempotencyKey,
        CancellationToken cancellationToken)
    {
        return PostAsync("supplier-switches", new { brandId, campaignId, fromSupplierId, toSupplierId, amount, currency }, idempotencyKey, cancellationToken);
    }

    private async Task<PlacedOrder> PostAsync(string path, object body, string idempotencyKey, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(body) };
        request.Headers.Add("Idempotency-Key", idempotencyKey);

        try
        {
            using var response = await httpClientFactory.CreateClient(HttpClientNames.CompanyApi).SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var detail = await response.Content.ReadAsStringAsync(cancellationToken);
                throw new BadGatewayException($"Company API returned {(int)response.StatusCode}: {detail}");
            }

            var order = await response.Content.ReadFromJsonAsync<PlacedOrder>(cancellationToken)
                ?? throw new BadGatewayException("Company API returned an empty order.");

            return order with { Replayed = response.StatusCode == HttpStatusCode.OK };
        }
        catch (HttpRequestException ex)
        {
            throw new BadGatewayException(ex.Message, ex);
        }
    }
}
