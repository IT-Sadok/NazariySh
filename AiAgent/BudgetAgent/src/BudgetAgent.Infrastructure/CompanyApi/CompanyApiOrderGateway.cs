using System.Net;
using System.Net.Http.Json;
using BudgetAgent.Application.Models.Execution;
using BudgetAgent.Application.Exceptions;
using BudgetAgent.Application.Execution;
using BudgetAgent.Infrastructure.Mapping;
using CompanyManagement.Common.Exceptions;

namespace BudgetAgent.Infrastructure.CompanyApi;

public class CompanyApiOrderGateway(HttpClient httpClient) : ICompanyOrderGateway
{
    public Task<PlacedOrder> IncreaseCampaignBudgetAsync(
        IncreaseBudgetRequest request,
        string idempotencyKey,
        CancellationToken cancellationToken)
    {
        return PostAsync($"campaigns/{request.CampaignId}/budget-increases", request.ToModel(), idempotencyKey, cancellationToken);
    }

    public Task<PlacedOrder> OrderPlacementAsync(
        PlacementOrderRequest request,
        string idempotencyKey,
        CancellationToken cancellationToken)
    {
        return PostAsync($"campaigns/{request.CampaignId}/order-placement", request.ToModel(), idempotencyKey, cancellationToken);
    }

    public Task<PlacedOrder> SwitchSupplierAsync(
        SupplierSwitchRequest request,
        string idempotencyKey,
        CancellationToken cancellationToken)
    {
        return PostAsync($"campaigns/{request.CampaignId}/switch-supplier", request.ToModel(), idempotencyKey, cancellationToken);
    }

    private async Task<PlacedOrder> PostAsync<TBody>(string path, TBody body, string idempotencyKey, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(body) };
        request.Headers.Add("Idempotency-Key", idempotencyKey);

        try
        {
            using var response = await httpClient.SendAsync(request, cancellationToken);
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
