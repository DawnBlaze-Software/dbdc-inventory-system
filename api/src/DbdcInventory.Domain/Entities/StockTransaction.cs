using DbdcInventory.Domain.Common;
using DbdcInventory.Domain.Enums;

namespace DbdcInventory.Domain.Entities;

public class StockTransaction : BaseEntity
{
    public Guid ProductId { get; private set; }
    public TransactionType Type { get; private set; }
    public int Quantity { get; private set; }
    public string? Reference { get; private set; }
    public string? Notes { get; private set; }
    public string CreatedByUserId { get; private set; } = string.Empty;

    public Product? Product { get; private set; }

    protected StockTransaction() { }

    public StockTransaction(Guid productId, TransactionType type, int quantity,
        string? reference, string? notes, string createdByUserId)
    {
        ProductId = productId;
        Type = type;
        Quantity = quantity;
        Reference = reference;
        Notes = notes;
        CreatedByUserId = createdByUserId;
    }
}
