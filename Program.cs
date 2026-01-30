using Microsoft.EntityFrameworkCore;
using products_back.DataSimulation;
using products_back.Models;

namespace products_back
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

         


            // Add services to the container.
            builder.Services.AddControllers();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Add DbContext for InMemory database.
            builder.Services.AddDbContext<ProductDataSimulation>(options =>
            options.UseInMemoryDatabase("ProductsDb"));

            // Cors for React call Api
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowReact",
                  policy =>
                  {
                      policy.WithOrigins("http://localhost:3000")
                      .AllowAnyHeader()
                      .AllowAnyMethod();
                  });

            });
            var app = builder.Build();


            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ProductDataSimulation>();
                context.Products.AddRange(
            new Product { Id = 1, Name = "Laptop", Description = "Gaming laptop", price = 1400 },
            new Product { Id = 2, Name = "phone", Description = "Smartphone", price = 700 },
            new Product { Id = 3, Name = "HeadPhone", Description = "Wireless headphones", price = 100 }
            );
                context.SaveChanges();
            
            }
                  
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseCors("AllowReact");

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
