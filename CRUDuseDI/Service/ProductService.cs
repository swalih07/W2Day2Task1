using CRUDuseDI.Model;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CRUDuseDI.Service
{
    public class ProductService
    {
        private static List<Product> item = new List<Product>
        {
            new Product { Id = 1, ProductName = "Rice" , Price = 70},
            new Product { Id = 2, ProductName = "Wheat", Price = 60 },
            new Product { Id = 3, ProductName = "Sugar", Price = 45 },
            new Product { Id = 4, ProductName = "Milk", Price = 30 },
            new Product { Id = 5, ProductName = "Oil", Price = 150 }

        };
        public List<Product> GetAllProducts()
        {
            return item;
        }
        public void AddProduct(Product product)
        {
            item.Add(product);
        }
        public bool UpdateProduct(int id,Product update)
        {
            var pro=item.FirstOrDefault(p=>p.Id==id);
            if (pro == null)
            {
                return false;
            }
            pro.ProductName = update.ProductName;
            pro.Price = update.Price;

            return true;
        }
        public bool DeleteProduct(int id)
        {
            var prod = item.FirstOrDefault(p => p.Id == id);
            if (prod == null)
            {
                return false;
            }
            item.Remove(prod);
            return true;
        }
    }
}
