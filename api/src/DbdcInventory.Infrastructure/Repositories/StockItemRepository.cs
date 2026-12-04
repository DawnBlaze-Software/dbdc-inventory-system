using DbdcInventory.Application.Interfaces.Repositories;
using DbdcInventory.Domain.Entities;
using DbdcInventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DbdcInventory.Infrastructure.Repositories;

public class StockItemRepository(ApplicationDbContext context)
    : Repository<StockItem>(context), IStockItemRepository
{
    public async Task<StockItem?> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default) =>
        await _dbSet
            .Include(s => s.Product)
            .FirstOrDefaultAsync(s => s.ProductId == productId, cancellationToken);

    public async Task<IEnumerable<StockItem>> GetLowStockItemsAsync(CancellationToken cancellationToken = default) =>
        await _dbSet
            .Include(s => s.Product)
            .Where(s => s.Product != null && s.Quantity <= s.Product.ReorderLevel)
            .ToListAsync(cancellationToken);
}
