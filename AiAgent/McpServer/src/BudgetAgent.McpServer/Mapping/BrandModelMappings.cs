using BudgetAgent.McpServer.CompanyApi.Models;
using BudgetAgent.McpServer.Models;

namespace BudgetAgent.McpServer.Mapping;

public static class BrandModelMappings
{
    public static ActiveBrand ToActiveBrand(this BrandModel brand)
    {
        return new ActiveBrand(brand.Id, brand.Name, brand.PoId!.Value, brand.PoStart!.Value, brand.PoEnd!.Value, brand.Currency!);
    }
}
