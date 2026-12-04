namespace DbdcInventory.Application.DTOs.Inventory;

public record StockItemResponse(
    Guid Id,
    Guid ProductId,
    string ProductName,
    string ProductSKU,
    int Quantity,
    int ReorderLevel,
    bool IsLowStock,
    string? Location
);
