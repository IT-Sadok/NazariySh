namespace CompanyManagement.Application.Models.PurchaseOrders;

public record PoBalance(decimal Total, decimal Allocated, decimal Delivered)
{
    public decimal Unallocated
    {
        get
        {
            return Total - Allocated;
        }
    }

    public decimal Undelivered
    {
        get
        {
            return Total - Delivered;
        }
    }
}
