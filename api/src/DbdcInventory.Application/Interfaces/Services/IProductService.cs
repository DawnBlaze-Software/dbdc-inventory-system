using DbdcInventory.Application.Common;
using DbdcInventory.Application.DTOs.Products;

namespace DbdcInventory.Application.Interfaces.Services;

public interface IProductService
{
    Task<PaginatedResult<ProductResponse>> GetPagedAsync(PaginationRequest request, CancellationToken ct = default);
    Task<ProductResponse?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken ct = default);
    Task<ProductResponse> UpdateAsync(Guid id, UpdateProductRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
