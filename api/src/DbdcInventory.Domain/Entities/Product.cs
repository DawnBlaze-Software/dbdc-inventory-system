using DbdcInventory.Domain.Common;

namespace DbdcInventory.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string SKU { get; private set; } = string.Empty;
    public decimal PurchasePrice { get; private set; }
    public decimal SellingPrice { get; private set; }
    public Guid CategoryId { get; private set; }
    public Guid? SupplierId { get; private set; }
    public int ReorderLevel { get; private set; }
    public bool IsActive { get; private set; } = true;

    public Category? Category { get; private set; }
    public Supplier? Supplier { get; private set; }
    public StockItem? StockItem { get; private set; }

    protected Product() { }

    public Product(string name, string? description, string sku, decimal purchasePrice,
        decimal sellingPrice, Guid categoryId, Guid? supplierId, int reorderLevel)
    {
        Name = name;
        Description = description;
        SKU = sku;
        PurchasePrice = purchasePrice;
        SellingPrice = sellingPrice;
        CategoryId = categoryId;
        SupplierId = supplierId;
        ReorderLevel = reorderLevel;
    }

    public void Update(string name, string? description, decimal purchasePrice,
        decimal sellingPrice, Guid categoryId, Guid? supplierId, int reorderLevel, bool isActive)
    {
        Name = name;
        Description = description;
        PurchasePrice = purchasePrice;
        SellingPrice = sellingPrice;
        CategoryId = categoryId;
        SupplierId = supplierId;
        ReorderLevel = reorderLevel;
        IsActive = isActive;
        UpdatedAt = DateTime.UtcNow;
    }
}
