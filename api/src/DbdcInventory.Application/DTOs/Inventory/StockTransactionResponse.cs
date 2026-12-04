using DbdcInventory.Domain.Enums;

namespace DbdcInventory.Application.DTOs.Inventory;

public record StockTransactionResponse(
    Guid Id,
    Guid ProductId,
    string ProductName,
    TransactionType Type,
    string TypeName,
    int Quantity,
    string? Reference,
    string? Notes,
    string CreatedByUserId,
    DateTime CreatedAt
);
