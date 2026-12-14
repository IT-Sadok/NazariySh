using CompanyManagement.Application.Models.PurchaseOrders;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Mapping;

public static class PoLineMappings
{
    public static PoLineResponse ToResponse(this PoLine line)
    {
        return new PoLineResponse(line.LineId, line.PoId, line.Description, line.Amount, line.Currency);
    }
}
