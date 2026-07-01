using DbdcInventory.Domain.Entities;

namespace DbdcInventory.Application.Interfaces.Repositories;

public interface IStockItemRepository : IRepository<StockItem>
{
    Task<StockItem?> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default);
    Task<IEnumerable<StockItem>> GetLowStockItemsAsync(CancellationToken cancellationToken = default);
}
