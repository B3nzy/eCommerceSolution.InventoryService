using eCommerce.Microservices.Events.Order;
using eCommerceSolution.InventoryService.Data;
using MassTransit;

namespace eCommerceSolution.InventoryService.Consumers;

public class OrderPlacedConsumer : IConsumer<OrderPlaced>
{
    private readonly ILogger<OrderPlacedConsumer> _logger;
    private readonly ApplicationDbContext _dbContext;

    public OrderPlacedConsumer(ILogger<OrderPlacedConsumer> logger, ApplicationDbContext dbContext)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task Consume(ConsumeContext<OrderPlaced> context)
    {
        OrderPlaced orderPlaced = context.Message; 
        orderPlaced?.OrderItems?.ForEach(item =>
        {
            var productStock = _dbContext.ProductQuantityInStocks.FirstOrDefault(p => p.ProductId == item.ProductId);
            if (productStock != null)
            {
                productStock.QuantityInStock -= item.Quantity;
                productStock.LastUpdated = DateTime.UtcNow;
            }
        });

        await _dbContext.SaveChangesAsync();
    }
}
