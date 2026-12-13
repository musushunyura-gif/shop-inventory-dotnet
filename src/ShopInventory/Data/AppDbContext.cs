using Microsoft.EntityFrameworkCore;
using ShopInventory.Models;

namespace ShopInventory.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
}
