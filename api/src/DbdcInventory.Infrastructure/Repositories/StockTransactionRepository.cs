using DbdcInventory.Application.Interfaces.Repositories;
using DbdcInventory.Domain.Entities;
using DbdcInventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DbdcInventory.Infrastructure.Repositories;

public class StockTransactionRepository(ApplicationDbContext context)
    : Repository<StockTransaction>(context), IStockTransactionRepository
{
    public async Task<IEnumerable<StockTransaction>> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default) =>
        await _dbSet
            .Include(t => t.Product)
            .Where(t => t.ProductId == productId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<IEnumerable<StockTransaction>> GetPagedAsync(int page, int pageSize, Guid? productId = null, CancellationToken cancellationToken = default) =>
        await _dbSet
            .Include(t => t.Product)
            .Where(t => productId == null || t.ProductId == productId)
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
}
