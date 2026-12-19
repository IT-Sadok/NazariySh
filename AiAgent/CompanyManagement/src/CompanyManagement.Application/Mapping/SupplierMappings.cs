using CompanyManagement.Application.Models.Suppliers;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Mapping;

public static class SupplierMappings
{
    public static SupplierResponse ToResponse(this Supplier supplier)
    {
        return new SupplierResponse(supplier.Id, supplier.Name, supplier.Notes);
    }
}
