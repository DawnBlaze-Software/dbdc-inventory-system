using DbdcInventory.Application.Common;
using DbdcInventory.Application.DTOs.Inventory;

namespace DbdcInventory.Application.Interfaces.Services;

public interface IInventoryService
{
    Task<IEnumerable<StockItemResponse>> GetAllStockAsync(CancellationToken ct = default);
    Task<IEnumerable<StockItemResponse>> GetLowStockAsync(CancellationToken ct = default);
    Task<StockItemResponse?> GetStockByProductIdAsync(Guid productId, CancellationToken ct = default);
    Task<StockTransactionResponse> ProcessTransactionAsync(CreateStockTransactionRequest request, CancellationToken ct = default);
    Task<PaginatedResult<StockTransactionResponse>> GetTransactionsAsync(PaginationRequest paginationReq, Guid? productId = null, CancellationToken ct = default);
}
