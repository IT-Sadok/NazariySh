using System.ComponentModel.DataAnnotations;

namespace CompanyManagement.Application.Pagination;

public class PageOptions
{
    public const int DefaultPageNumber = 1;
    public const int DefaultPageSize = 10;

    [Range(1, int.MaxValue, ErrorMessage = "Page number must be greater than 0.")]
    public int PageNumber { get; set; } = DefaultPageNumber;

    [Range(1, int.MaxValue, ErrorMessage = "Page size must be greater than 0.")]
    public int PageSize { get; set; } = DefaultPageSize;
}
