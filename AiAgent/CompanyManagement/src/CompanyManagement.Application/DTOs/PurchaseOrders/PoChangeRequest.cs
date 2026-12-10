namespace CompanyManagement.Application.DTOs.PurchaseOrders;

public record PoChangeRequest(int PoId, decimal AddAmount, string? Description);
