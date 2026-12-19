using CompanyManagement.Common.Pagination;

namespace BudgetAgent.McpServer.CompanyApi.Models;

public class InvoicesQueryRequest : PageOptions
{
    public required DateOnly From { get; set; }

    public required DateOnly To { get; set; }

    public int? PoId { get; set; }
}
