using DbdcInventory.Application.Common;
using DbdcInventory.Application.DTOs.Products;
using DbdcInventory.Application.Interfaces.Repositories;
using DbdcInventory.Application.Interfaces.Services;
using DbdcInventory.Domain.Entities;
using DbdcInventory.Domain.Exceptions;

namespace DbdcInventory.Application.Services;

public class ProductService(IProductRepository productRepository) : IProductService
{
    public async Task<PaginatedResult<ProductResponse>> GetPagedAsync(PaginationRequest request, CancellationToken ct = default)
    {
        var products = await productRepository.GetPagedAsync(request.ValidPage, request.ValidPageSize, request.Search, ct);
        var count = await productRepository.GetPagedCountAsync(request.Search, ct);

        return new PaginatedResult<ProductResponse>
        {
            Items = products.Select(MapToResponse),
            TotalCount = count,
            Page = request.ValidPage,
            PageSize = request.ValidPageSize
        };
    }

    public async Task<ProductResponse?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var product = await productRepository.GetByIdAsync(id, ct);
        return product is null ? null : MapToResponse(product);
    }

    public async Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken ct = default)
    {
        if (await productRepository.SkuExistsAsync(request.SKU, cancellationToken: ct))
            throw new DomainException($"SKU '{request.SKU}' is already in use.");

        var product = new Product(
            request.Name, request.Description, request.SKU,
            request.PurchasePrice, request.SellingPrice, request.CategoryId, request.SupplierId, request.ReorderLevel);

        await productRepository.AddAsync(product, ct);
        return MapToResponse(product);
    }

    public async Task<ProductResponse> UpdateAsync(Guid id, UpdateProductRequest request, CancellationToken ct = default)
    {
        var product = await productRepository.GetByIdAsync(id, ct)
            ?? throw new DomainException($"Product '{id}' not found.");

        product.Update(request.Name, request.Description, request.PurchasePrice,
            request.SellingPrice, request.CategoryId, request.SupplierId, request.ReorderLevel, request.IsActive);

        await productRepository.UpdateAsync(product, ct);
        return MapToResponse(product);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var product = await productRepository.GetByIdAsync(id, ct)
            ?? throw new DomainException($"Product '{id}' not found.");

        product.SoftDelete();
        await productRepository.UpdateAsync(product, ct);
    }

    private static ProductResponse MapToResponse(Product p) => new(
        p.Id, p.Name, p.Description, p.SKU, p.PurchasePrice, p.SellingPrice,
        p.CategoryId, p.Category?.Name,
        p.SupplierId, p.Supplier?.Name,
        p.ReorderLevel, p.IsActive, p.StockItem?.Quantity,
        p.CreatedAt, p.UpdatedAt);
}
