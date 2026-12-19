using CompanyManagement.Common.Pagination;

namespace CompanyManagement.Application.Models.Invoices;

public class InvoicesQueryRequest : PageOptions
{
    public required int BrandId { get; set; }

    public DateOnly? From { get; set; }

    public DateOnly? To { get; set; }

    public int? PoId { get; set; }
}
