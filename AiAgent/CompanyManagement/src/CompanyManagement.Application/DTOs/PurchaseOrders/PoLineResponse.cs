namespace CompanyManagement.Application.DTOs.PurchaseOrders;

public record PoLineResponse(int LineId, int PoId, string Description, decimal Amount, string Currency);
