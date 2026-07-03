using MediatR;

namespace eCommerceSolution.InventoryService.Models.DTOs.GetInventoryByProductId;

public class GetInventoryByProductIdRequest :IRequest<GetInventoryByProductIdResponse>
{
    public Guid ProductId { get; set; }
}
