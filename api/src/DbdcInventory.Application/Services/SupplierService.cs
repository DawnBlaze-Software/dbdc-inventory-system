using DbdcInventory.Application.DTOs.Suppliers;
using DbdcInventory.Application.Interfaces.Repositories;
using DbdcInventory.Application.Interfaces.Services;
using DbdcInventory.Domain.Entities;
using DbdcInventory.Domain.Exceptions;

namespace DbdcInventory.Application.Services;

public class SupplierService(ISupplierRepository supplierRepository) : ISupplierService
{
    public async Task<IEnumerable<SupplierResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var suppliers = await supplierRepository.GetAllAsync(ct);
        return suppliers.Select(MapToResponse);
    }

    public async Task<SupplierResponse?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var supplier = await supplierRepository.GetByIdAsync(id, ct);
        return supplier is null ? null : MapToResponse(supplier);
    }

    public async Task<SupplierResponse> CreateAsync(CreateSupplierRequest request, CancellationToken ct = default)
    {
        if (await supplierRepository.NameExistsAsync(request.Name, cancellationToken: ct))
            throw new DomainException($"Supplier '{request.Name}' already exists.");

        var supplier = new Supplier(request.Name, request.ContactEmail, request.ContactPhone, request.Address);
        await supplierRepository.AddAsync(supplier, ct);
        return MapToResponse(supplier);
    }

    public async Task<SupplierResponse> UpdateAsync(Guid id, CreateSupplierRequest request, CancellationToken ct = default)
    {
        var supplier = await supplierRepository.GetByIdAsync(id, ct)
            ?? throw new DomainException($"Supplier '{id}' not found.");

        if (await supplierRepository.NameExistsAsync(request.Name, id, ct))
            throw new DomainException($"Supplier '{request.Name}' already exists.");

        supplier.Update(request.Name, request.ContactEmail, request.ContactPhone, request.Address);
        await supplierRepository.UpdateAsync(supplier, ct);
        return MapToResponse(supplier);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var supplier = await supplierRepository.GetByIdAsync(id, ct)
            ?? throw new DomainException($"Supplier '{id}' not found.");

        supplier.SoftDelete();
        await supplierRepository.UpdateAsync(supplier, ct);
    }

    private static SupplierResponse MapToResponse(Supplier s) =>
        new(s.Id, s.Name, s.ContactEmail, s.ContactPhone, s.Address, s.CreatedAt);
}
