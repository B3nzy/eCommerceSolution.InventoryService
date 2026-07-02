using eCommerceSolution.InventoryService.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace eCommerceSolution.InventoryService.Data;

public class ApplicationDbContext : DbContext
{
    public DbSet<ProductQuantityInStock> ProductQuantityInStocks { get; set; }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

}
