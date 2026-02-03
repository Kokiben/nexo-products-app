using Microsoft.EntityFrameworkCore;
using products_back.Models;



namespace products_back.DataSimulation
{
    public class ProductDataSimulation : DbContext
    {
        public ProductDataSimulation(DbContextOptions<ProductDataSimulation> options): base(options)
        {

        }
        public DbSet<Product> Products { get; set; }
        public DbSet<User> Users { get; set; }

        
    }
}
