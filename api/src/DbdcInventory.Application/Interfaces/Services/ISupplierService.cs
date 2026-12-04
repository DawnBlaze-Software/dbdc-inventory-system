using DbdcInventory.Application.DTOs.Suppliers;

namespace DbdcInventory.Application.Interfaces.Services;

public interface ISupplierService
{
    Task<IEnumerable<SupplierResponse>> GetAllAsync(CancellationToken ct = default);
    Task<SupplierResponse?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<SupplierResponse> CreateAsync(CreateSupplierRequest request, CancellationToken ct = default);
    Task<SupplierResponse> UpdateAsync(Guid id, CreateSupplierRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
