using CompanyManagement.Common.Pagination;

namespace CompanyManagement.Application.Models.Invoices;

public class InvoicePageResponse : PagedList<InvoiceResponse>
{
    public InvoicePageResponse()
    {
    }

    public InvoicePageResponse(
        ICollection<InvoiceResponse> items,
        int pageNumber,
        int pageSize,
        int totalCount,
        decimal totalAmount)
        : base(items, pageNumber, pageSize, totalCount)
    {
        TotalAmount = totalAmount;
    }

    public decimal TotalAmount { get; set; }
}
