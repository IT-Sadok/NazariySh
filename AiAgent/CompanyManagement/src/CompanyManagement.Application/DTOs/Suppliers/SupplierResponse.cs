using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.DTOs.Suppliers;

public record SupplierResponse(int Id, string Name, string Notes)
{
    public static SupplierResponse From(Supplier supplier)
    {
        return new SupplierResponse(supplier.Id, supplier.Name, supplier.Notes);
    }
}
