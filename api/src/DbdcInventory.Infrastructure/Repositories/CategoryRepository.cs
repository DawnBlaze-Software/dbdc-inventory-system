using DbdcInventory.Application.Interfaces.Repositories;
using DbdcInventory.Domain.Entities;
using DbdcInventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DbdcInventory.Infrastructure.Repositories;

public class CategoryRepository(ApplicationDbContext context)
    : Repository<Category>(context), ICategoryRepository
{
    public async Task<bool> NameExistsAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default) =>
        await _dbSet.AnyAsync(
            c => c.Name == name && (excludeId == null || c.Id != excludeId),
            cancellationToken);
}
