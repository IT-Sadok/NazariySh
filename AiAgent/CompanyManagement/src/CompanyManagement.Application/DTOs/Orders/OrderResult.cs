namespace CompanyManagement.Application.DTOs.Orders;

public record OrderResult(ExecutedOrderResponse Order, bool Created);
