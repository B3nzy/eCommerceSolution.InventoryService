using eCommerceSolution.InventoryService.Models.DTOs.GetInventoryByProductId;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace eCommerceSolution.InventoryService.Controllers;

[Route("api/[controller]")]
[ApiController]
public class InventoryManagementController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<InventoryManagementController> _logger;

    public InventoryManagementController(IMediator mediator, ILogger<InventoryManagementController> logger)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    [HttpGet("get-inventory-by-product-id/{productId}")]
    public async Task<IActionResult> GetInventoryByProductId([FromRoute] Guid productId)
    {
        var sw = Stopwatch.StartNew();

        try
        {
            GetInventoryByProductIdRequest getInventoryByProductIdRequest = new GetInventoryByProductIdRequest
            {
                ProductId = productId
            };

            GetInventoryByProductIdResponse getInventoryByProductIdResponse = await _mediator.Send(getInventoryByProductIdRequest);

            if (getInventoryByProductIdResponse != null)
            {
                return Ok(getInventoryByProductIdResponse);
            }
            else
            {
                return BadRequest("Inventory not found for the given product ID.");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while getting inventory by product ID: {ProductId}", productId);
            return StatusCode(500, "An error occurred while processing your request.");
        }
        finally
        {
            sw.Stop();
            _logger.LogInformation("GetInventoryByProductId executed in {ElapsedMilliseconds} ms", sw.ElapsedMilliseconds);

        }
    }
}
