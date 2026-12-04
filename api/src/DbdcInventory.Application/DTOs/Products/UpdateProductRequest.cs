namespace DbdcInventory.Application.DTOs.Products;

public record UpdateProductRequest(
    string Name,
    string? Description,
    decimal PurchasePrice,
    decimal SellingPrice,
    Guid CategoryId,
    Guid? SupplierId,
    int ReorderLevel,
    bool IsActive
);
