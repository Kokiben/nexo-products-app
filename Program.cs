using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using products_back.DataSimulation;
using products_back.Models;
using products_back.Services;
using products_back.Config;
using System.Text;
using BCrypt.Net;



namespace products_back
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();

            // Learn more about configuring Swagger/OpenAPI 
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerWithJwt();

            builder.Services.AddScoped<JwtHelper>();

            builder.Services.AddScoped<AuthService>();
            builder.Services.AddScoped<ProductService>();

            builder.Services.AddJwtAuthentication(builder.Configuration);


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

            // Seed Data (users + products)
            using (var scope = app.Services.CreateScope())
            {
                var data = scope.ServiceProvider.GetRequiredService<ProductDataSimulation>();
                DataInMemory.DbSeeder(data);

            }

                // Configure the HTTP request pipeline.
                if (app.Environment.IsDevelopment())
                {
                    app.UseSwagger();
                    app.UseSwaggerUI();
                }

            app.UseHttpsRedirection(); 
              

                app.UseCors("AllowReact");

                app.UseAuthentication();
                app.UseAuthorization();


                app.MapControllers();

                app.Run();
            }
        }
    }
