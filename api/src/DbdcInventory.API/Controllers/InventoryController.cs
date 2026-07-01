using DbdcInventory.Application.Common;
using DbdcInventory.Application.DTOs.Inventory;
using DbdcInventory.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DbdcInventory.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InventoryController(IInventoryService inventoryService) : ControllerBase
{
    [HttpGet("stock")]
    [ProducesResponseType(typeof(IEnumerable<StockItemResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllStock(CancellationToken ct) =>
        Ok(await inventoryService.GetAllStockAsync(ct));

    [HttpGet("stock/low")]
    [ProducesResponseType(typeof(IEnumerable<StockItemResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLowStock(CancellationToken ct) =>
        Ok(await inventoryService.GetLowStockAsync(ct));

    [HttpGet("stock/product/{productId:guid}")]
    [ProducesResponseType(typeof(StockItemResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetStockByProduct(Guid productId, CancellationToken ct)
    {
        var stock = await inventoryService.GetStockByProductIdAsync(productId, ct);
        return stock is null ? NotFound() : Ok(stock);
    }

    [HttpPost("transactions")]
    [Authorize(Roles = "Admin,Manager,Staff")]
    [ProducesResponseType(typeof(StockTransactionResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ProcessTransaction([FromBody] CreateStockTransactionRequest request, CancellationToken ct)
    {
        var result = await inventoryService.ProcessTransactionAsync(request, ct);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpGet("transactions")]
    [ProducesResponseType(typeof(PaginatedResult<StockTransactionResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTransactions(
        [FromQuery] PaginationRequest request,
        [FromQuery] Guid? productId,
        CancellationToken ct) =>
        Ok(await inventoryService.GetTransactionsAsync(request, productId, ct));
}
