using DbdcInventory.Domain.Entities;

namespace DbdcInventory.Application.Interfaces.Repositories;

public interface IStockTransactionRepository : IRepository<StockTransaction>
{
    Task<IEnumerable<StockTransaction>> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default);
    Task<IEnumerable<StockTransaction>> GetPagedAsync(int page, int pageSize, Guid? productId = null, CancellationToken cancellationToken = default);
}
