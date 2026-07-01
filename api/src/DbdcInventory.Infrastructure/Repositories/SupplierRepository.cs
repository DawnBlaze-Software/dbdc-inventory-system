using DbdcInventory.Application.Interfaces.Repositories;
using DbdcInventory.Domain.Entities;
using DbdcInventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DbdcInventory.Infrastructure.Repositories;

public class SupplierRepository(ApplicationDbContext context)
    : Repository<Supplier>(context), ISupplierRepository
{
    public async Task<bool> NameExistsAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default) =>
        await _dbSet.AnyAsync(
            s => s.Name == name && (excludeId == null || s.Id != excludeId),
            cancellationToken);
}
