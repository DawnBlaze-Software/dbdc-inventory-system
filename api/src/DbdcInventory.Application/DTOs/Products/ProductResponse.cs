namespace DbdcInventory.Application.DTOs.Products;

public record ProductResponse(
    Guid Id,
    string Name,
    string? Description,
    string SKU,
    decimal PurchasePrice,
    decimal SellingPrice,
    Guid CategoryId,
    string? CategoryName,
    Guid? SupplierId,
    string? SupplierName,
    int ReorderLevel,
    bool IsActive,
    int? CurrentStock,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
