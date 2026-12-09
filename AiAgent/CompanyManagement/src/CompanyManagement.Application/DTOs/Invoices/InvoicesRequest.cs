using CompanyManagement.Application.Pagination;

namespace CompanyManagement.Application.DTOs.Invoices;

public class InvoicesRequest : PageOptions
{
    public DateOnly? From { get; set; }

    public DateOnly? To { get; set; }

    public int? PoId { get; set; }
}
