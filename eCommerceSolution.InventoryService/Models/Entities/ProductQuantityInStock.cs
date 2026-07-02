using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eCommerceSolution.InventoryService.Models.Entities;

public class ProductQuantityInStock
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public Guid ProductId { get; set; }
    public int QuantityInStock { get; set; }
    public DateTime LastUpdated { get; set; }
}
