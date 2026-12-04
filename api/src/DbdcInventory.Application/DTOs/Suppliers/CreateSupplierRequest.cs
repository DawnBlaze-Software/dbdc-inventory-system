namespace DbdcInventory.Application.DTOs.Suppliers;

public record CreateSupplierRequest(
    string Name,
    string? ContactEmail,
    string? ContactPhone,
    string? Address
);
