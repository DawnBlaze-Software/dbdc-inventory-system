using DbdcInventory.Domain.Enums;

namespace DbdcInventory.Application.DTOs.Inventory;

public record CreateStockTransactionRequest(
    Guid ProductId,
    TransactionType Type,
    int Quantity,
    string? Reference,
    string? Notes
);
