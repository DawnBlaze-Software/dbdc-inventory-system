using DbdcInventory.Domain.Common;
using DbdcInventory.Domain.Exceptions;

namespace DbdcInventory.Domain.Entities;

public class StockItem : BaseEntity
{
    public Guid ProductId { get; private set; }
    public int Quantity { get; private set; }
    public string? Location { get; private set; }

    public Product? Product { get; private set; }

    protected StockItem() { }

    public StockItem(Guid productId, int quantity = 0, string? location = null)
    {
        ProductId = productId;
        Quantity = quantity;
        Location = location;
    }

    public void AddStock(int amount)
    {
        if (amount <= 0) throw new DomainException("Amount must be positive.");
        Quantity += amount;
        UpdatedAt = DateTime.UtcNow;
    }

    public void RemoveStock(int amount)
    {
        if (amount <= 0) throw new DomainException("Amount must be positive.");
        if (amount > Quantity) throw new DomainException($"Insufficient stock. Available: {Quantity}, requested: {amount}.");
        Quantity -= amount;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AdjustStock(int newQuantity)
    {
        if (newQuantity < 0) throw new DomainException("Quantity cannot be negative.");
        Quantity = newQuantity;
        UpdatedAt = DateTime.UtcNow;
    }
}
