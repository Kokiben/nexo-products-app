using products_back.Models;
using BCrypt.Net;



namespace products_back.DataSimulation
{
    public class DataInMemory
    {
        public static void DbSeeder(ProductDataSimulation productData)

        {
            if (!productData.Users.Any())
            {
                productData.Users.Add(new User
                {
                    Username = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                    Role = "Admin"
                });

                productData.Products.AddRange(
            new Product { Id = 1, Name = "Laptop", Description = "Gaming laptop", price = 1400 },
            new Product { Id = 2, Name = "phone", Description = "Smartphone", price = 700 },
            new Product { Id = 3, Name = "HeadPhone", Description = "Wireless headphones", price = 100 }

           );
            
            productData.SaveChanges();

        }
    }
    }
}
