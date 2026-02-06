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

        public void AddNew(Product product)
        {
            if (_data.Products.Any())
                product.Id = _data.Products.Max(p => p.Id) + 1;
            else
                product.Id = 1;
            _data.Products.Add(product);
            _data.SaveChanges();
        }

        public Product? Update(int id, Product Updateproduct)
        {
            var product = _data.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return null;

            product.Name = Updateproduct.Name;
            product.Description = Updateproduct.Description;
            product.price = Updateproduct.price;

            _data.SaveChanges();
            return product;


        }
        public void Delete(int id)
        {
            var product = _data.Products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {

                _data.Products.Remove(product);
                _data.SaveChanges();
            }
          


        }
    }
}
