using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ProductService.Models;

namespace ProductService.Data
{
    public class ProductDbContext : DbContext
    {
        public ProductDbContext(DbContextOptions<ProductDbContext>options): base(options)
        {
            
        }
        public DbSet<Product> Products { get; set; }
    }
}
