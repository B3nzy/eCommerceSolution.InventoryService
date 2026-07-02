using eCommerce.Microservices.Events.Product;
using eCommerceSolution.InventoryService.Data;
using eCommerceSolution.InventoryService.Models.Entities;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace eCommerceSolution.InventoryService.Consumers;

public class ProductStockConsumer : IConsumer<ProductStock>
{
    private readonly ILogger<ProductStockConsumer> _logger;
    private readonly ApplicationDbContext _dbContext;

    public ProductStockConsumer(ILogger<ProductStockConsumer> logger, ApplicationDbContext dbContext)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task Consume(ConsumeContext<ProductStock> context)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            _logger.LogInformation("Received ProductStock event: {ProductId}, Quantity: {Quantity}", context.Message.ProductId, context.Message.QuantityInStock);
            ProductStock productStock = context.Message;

            var existingProductStock = await _dbContext.ProductQuantityInStocks
                .FirstOrDefaultAsync(p => p.ProductId == productStock.ProductId);

            if (existingProductStock != null)
            {
                existingProductStock.QuantityInStock = productStock.QuantityInStock;
                existingProductStock.LastUpdated = DateTime.UtcNow;
            }
            else
            {
                var newProductStock = new ProductQuantityInStock
                {
                    ProductId = productStock.ProductId,
                    QuantityInStock = productStock.QuantityInStock,
                    LastUpdated = DateTime.UtcNow
                };
                _dbContext.ProductQuantityInStocks.Add(newProductStock);
            }

            await _dbContext.SaveChangesAsync();

        }
        catch (Exception ex)
        {

        }
        finally
        {
            sw.Stop();
            _logger.LogInformation("Processed ProductStock event in {ElapsedMilliseconds} ms", sw.ElapsedMilliseconds);

        }
    }
}
