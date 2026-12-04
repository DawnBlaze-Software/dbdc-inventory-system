using DbdcInventory.Application.Interfaces.Repositories;
using DbdcInventory.Domain.Entities;
using DbdcInventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DbdcInventory.Infrastructure.Repositories;

public class ProductRepository(ApplicationDbContext context)
    : Repository<Product>(context), IProductRepository
{
    public override async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _dbSet
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .Include(p => p.StockItem)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task<Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken = default) =>
        await _dbSet
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .Include(p => p.StockItem)
            .FirstOrDefaultAsync(p => p.SKU == sku, cancellationToken);

    public async Task<IEnumerable<Product>> GetByCategoryAsync(Guid categoryId, CancellationToken cancellationToken = default) =>
        await _dbSet
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .Include(p => p.StockItem)
            .Where(p => p.CategoryId == categoryId)
            .ToListAsync(cancellationToken);

    public async Task<bool> SkuExistsAsync(string sku, Guid? excludeId = null, CancellationToken cancellationToken = default) =>
        await _dbSet.AnyAsync(p => p.SKU == sku && (excludeId == null || p.Id != excludeId), cancellationToken);

    public async Task<IEnumerable<Product>> GetPagedAsync(int page, int pageSize, string? search = null, CancellationToken cancellationToken = default) =>
        await _dbSet
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .Include(p => p.StockItem)
            .Where(p => search == null || p.Name.Contains(search) || p.SKU.Contains(search))
            .OrderBy(p => p.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

    public async Task<int> GetPagedCountAsync(string? search = null, CancellationToken cancellationToken = default) =>
        await _dbSet.CountAsync(
            p => search == null || p.Name.Contains(search) || p.SKU.Contains(search),
            cancellationToken);
}
