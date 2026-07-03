using eCommerceSolution.InventoryService.Data;
using eCommerceSolution.InventoryService.Models.DTOs.GetInventoryByProductId;
using eCommerceSolution.InventoryService.Models.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace eCommerceSolution.InventoryService.Handlers;

public class GetInventoryByProductIdHandler : IRequestHandler<GetInventoryByProductIdRequest, GetInventoryByProductIdResponse>
{
    private readonly ILogger<GetInventoryByProductIdHandler> _logger;
    private readonly ApplicationDbContext _dbContext;

    public GetInventoryByProductIdHandler(ILogger<GetInventoryByProductIdHandler> logger, ApplicationDbContext dbContext)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<GetInventoryByProductIdResponse> Handle(GetInventoryByProductIdRequest request, CancellationToken cancellationToken)
    {
        ProductQuantityInStock? productQuantityInStock = await _dbContext.ProductQuantityInStocks.FirstOrDefaultAsync(pi => pi.ProductId == request.ProductId);
        if (productQuantityInStock == null)
        {
            return null;
        }
        else
        {
            GetInventoryByProductIdResponse response = new GetInventoryByProductIdResponse()
            {
                ProductId = productQuantityInStock.ProductId,
                LastUpdated = productQuantityInStock.LastUpdated,
                QuantityInStock = productQuantityInStock.QuantityInStock
            };
            return response;
        }
    }
}
