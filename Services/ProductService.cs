using products_back.DataSimulation;
using products_back.Models;
namespace products_back.Services
{
    public class ProductService
    {
        public readonly ProductDataSimulation _data;
        
        public ProductService(ProductDataSimulation data)
        {
            _data = data;
        }

        public List<Product> GetAll()
        {
            return _data.Products.ToList();
        }

        public Product? GetProductById(int id)
        {
            return _data.Products.FirstOrDefault(p => p.Id == id);
        }
    }
}
