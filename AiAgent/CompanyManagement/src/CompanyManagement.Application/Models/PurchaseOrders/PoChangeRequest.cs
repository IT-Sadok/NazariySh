namespace CompanyManagement.Application.Models.PurchaseOrders;

public record PoChangeRequest(int PoId, decimal AddAmount, string? Description);
