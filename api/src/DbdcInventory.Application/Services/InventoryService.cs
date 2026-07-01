using DbdcInventory.Application.Common;
using DbdcInventory.Application.DTOs.Inventory;
using DbdcInventory.Application.Interfaces.Repositories;
using DbdcInventory.Application.Interfaces.Services;
using DbdcInventory.Domain.Entities;
using DbdcInventory.Domain.Enums;
using DbdcInventory.Domain.Exceptions;

namespace DbdcInventory.Application.Services;

public class InventoryService(
    IStockItemRepository stockItemRepository,
    IStockTransactionRepository transactionRepository,
    IProductRepository productRepository,
    ICurrentUserService currentUserService) : IInventoryService
{
    public async Task<IEnumerable<StockItemResponse>> GetAllStockAsync(CancellationToken ct = default)
    {
        var items = await stockItemRepository.GetAllAsync(ct);
        return items.Select(MapToStockResponse);
    }

    public async Task<IEnumerable<StockItemResponse>> GetLowStockAsync(CancellationToken ct = default)
    {
        var items = await stockItemRepository.GetLowStockItemsAsync(ct);
        return items.Select(MapToStockResponse);
    }

    public async Task<StockItemResponse?> GetStockByProductIdAsync(Guid productId, CancellationToken ct = default)
    {
        var item = await stockItemRepository.GetByProductIdAsync(productId, ct);
        return item is null ? null : MapToStockResponse(item);
    }

    public async Task<StockTransactionResponse> ProcessTransactionAsync(
        CreateStockTransactionRequest request, CancellationToken ct = default)
    {
        var product = await productRepository.GetByIdAsync(request.ProductId, ct)
            ?? throw new DomainException("Product not found.");

        var existingStock = await stockItemRepository.GetByProductIdAsync(request.ProductId, ct);
        bool isNew = existingStock is null;
        var stockItem = existingStock ?? new StockItem(request.ProductId);

        switch (request.Type)
        {
            case TransactionType.Received:
                stockItem.AddStock(request.Quantity);
                break;
            case TransactionType.Issued:
                stockItem.RemoveStock(request.Quantity);
                break;
            case TransactionType.Adjusted:
                stockItem.AdjustStock(request.Quantity);
                break;
        }

        if (isNew)
            await stockItemRepository.AddAsync(stockItem, ct);
        else
            await stockItemRepository.UpdateAsync(stockItem, ct);

        var transaction = new StockTransaction(
            request.ProductId, request.Type, request.Quantity,
            request.Reference, request.Notes,
            currentUserService.UserId ?? "system");

        await transactionRepository.AddAsync(transaction, ct);

        return new StockTransactionResponse(
            transaction.Id, transaction.ProductId, product.Name,
            transaction.Type, transaction.Type.ToString(),
            transaction.Quantity, transaction.Reference, transaction.Notes,
            transaction.CreatedByUserId, transaction.CreatedAt);
    }

    public async Task<PaginatedResult<StockTransactionResponse>> GetTransactionsAsync(
        PaginationRequest paginationReq, Guid? productId = null, CancellationToken ct = default)
    {
        var transactions = await transactionRepository.GetPagedAsync(
            paginationReq.ValidPage, paginationReq.ValidPageSize, productId, ct);

        var count = await transactionRepository.CountAsync(
            t => productId == null || t.ProductId == productId, ct);

        return new PaginatedResult<StockTransactionResponse>
        {
            Items = transactions.Select(t => new StockTransactionResponse(
                t.Id, t.ProductId, t.Product?.Name ?? string.Empty,
                t.Type, t.Type.ToString(), t.Quantity,
                t.Reference, t.Notes, t.CreatedByUserId, t.CreatedAt)),
            TotalCount = count,
            Page = paginationReq.ValidPage,
            PageSize = paginationReq.ValidPageSize
        };
    }

    private static StockItemResponse MapToStockResponse(StockItem item) => new(
        item.Id, item.ProductId,
        item.Product?.Name ?? string.Empty,
        item.Product?.SKU ?? string.Empty,
        item.Quantity,
        item.Product?.ReorderLevel ?? 0,
        item.Quantity <= (item.Product?.ReorderLevel ?? 0),
        item.Location);
}
