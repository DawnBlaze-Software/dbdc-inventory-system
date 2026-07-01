using DbdcInventory.Domain.Common;

namespace DbdcInventory.Domain.Entities;

public class Supplier : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? ContactEmail { get; private set; }
    public string? ContactPhone { get; private set; }
    public string? Address { get; private set; }

    public ICollection<Product> Products { get; private set; } = new List<Product>();

    protected Supplier() { }

    public Supplier(string name, string? contactEmail, string? contactPhone, string? address)
    {
        Name = name;
        ContactEmail = contactEmail;
        ContactPhone = contactPhone;
        Address = address;
    }

    public void Update(string name, string? contactEmail, string? contactPhone, string? address)
    {
        Name = name;
        ContactEmail = contactEmail;
        ContactPhone = contactPhone;
        Address = address;
        UpdatedAt = DateTime.UtcNow;
    }
}
