namespace DbdcInventory.Application.DTOs.Products;

public record CreateProductRequest(
    string Name,
    string? Description,
    string SKU,
    decimal PurchasePrice,
    decimal SellingPrice,
    Guid CategoryId,
    Guid? SupplierId,
    int ReorderLevel
);
