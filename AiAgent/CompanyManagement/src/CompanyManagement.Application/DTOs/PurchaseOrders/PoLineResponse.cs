using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.DTOs.PurchaseOrders;

public record PoLineResponse(int LineId, int PoId, string Description, decimal Amount, string Currency)
{
    public static PoLineResponse From(PoLine line)
    {
        return new PoLineResponse(line.LineId, line.PoId, line.Description, line.Amount, line.Currency);
    }
}
