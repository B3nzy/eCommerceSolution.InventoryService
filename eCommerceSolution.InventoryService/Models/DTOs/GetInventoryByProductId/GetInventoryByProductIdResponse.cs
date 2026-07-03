namespace eCommerceSolution.InventoryService.Models.DTOs.GetInventoryByProductId;

public class GetInventoryByProductIdResponse
{
    public Guid ProductId { get; set; }
    public int QuantityInStock { get; set; }
    public DateTime LastUpdated { get; set; }
}
