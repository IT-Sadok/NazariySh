namespace CompanyManagement.Application.Models.Orders;

public record OrderResult(ExecutedOrderResponse Order, bool Created);
