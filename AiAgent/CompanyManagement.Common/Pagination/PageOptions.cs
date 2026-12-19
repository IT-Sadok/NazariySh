using System.ComponentModel.DataAnnotations;

namespace CompanyManagement.Common.Pagination;

public class PageOptions
{
    [Range(PageDefaults.MinPageValue, int.MaxValue, ErrorMessage = "Page number must be greater than 0.")]
    public int? PageNumber { get; set; }

    [Range(PageDefaults.MinPageValue, int.MaxValue, ErrorMessage = "Page size must be greater than 0.")]
    public int? PageSize { get; set; }

    public int Page => Math.Max(PageNumber ?? PageDefaults.DefaultPageNumber, PageDefaults.MinPageValue);

    public int Size => Math.Clamp(PageSize ?? PageDefaults.DefaultPageSize, PageDefaults.MinPageValue, PageDefaults.MaxPageSize);
}
