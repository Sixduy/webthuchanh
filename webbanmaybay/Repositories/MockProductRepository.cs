using System.Xml.Linq;
using webbanmaybay.Models;

namespace webbanmaybay.Repositories
{
    public class MockProductRepository : IProductRepository
    {
        private readonly List<Product> _products;
        public MockProductRepository()
        {
            _products = new List<Product>
            {
                new Product { Id = 1, Name = "Boeing 787", Price = 248000000, CategoryId = 1, ImageUrl = "https://images.unsplash.com/photo-1540962351504-03099e0a754b?q=80&w=1000", Description = "Siêu phi cơ thân rộng." },
                new Product { Id = 2, Name = "Gulfstream G700", Price = 75000000, CategoryId = 3, ImageUrl = "https://jetservicenl.com/files/aircraft/gulfstream-g700.1.jpg", Description = "Chuyên cơ cá nhân hạng sang." }
            };
        }
        public IEnumerable<Product> GetAll() => _products;
        public Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);
        public void Add(Product product) { product.Id = _products.Any() ? _products.Max(p => p.Id) + 1 : 1; _products.Add(product); }
        public void Update(Product product)
        {
            var existing = GetById(product.Id);
            if (existing != null) { existing.Name = product.Name; existing.Price = product.Price; existing.Description = product.Description; existing.CategoryId = product.CategoryId; existing.ImageUrl = product.ImageUrl; }
        }
        public void Delete(int id) { var p = GetById(id); if (p != null) _products.Remove(p); }
    }
}
