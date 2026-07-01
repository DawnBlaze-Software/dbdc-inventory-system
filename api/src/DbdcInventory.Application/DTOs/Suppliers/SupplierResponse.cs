namespace DbdcInventory.Application.DTOs.Suppliers;

public record SupplierResponse(
    Guid Id,
    string Name,
    string? ContactEmail,
    string? ContactPhone,
    string? Address,
    DateTime CreatedAt
);
