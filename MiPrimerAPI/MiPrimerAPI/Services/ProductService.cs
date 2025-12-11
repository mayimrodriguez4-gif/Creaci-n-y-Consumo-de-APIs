using MiPrimerAPI.Models;
using MiPrimerAPI.Repositories;

namespace MiPrimerAPI.Services
{
    public class ProductService
    {
        private readonly IProductRepository _repo;
        public ProductService(IProductRepository repo) => _repo = repo;

        public Task<IEnumerable<Product>> GetAllProducts() => _repo.GetAllAsync();

        public Task<Product?> GetProductById(int id) => _repo.GetByIdAsync(id);

        public Task AddProduct(Product product) => _repo.AddAsync(product);

        public Task UpdateProduct(Product product) => _repo.UpdateAsync(product);

        public Task DeleteProduct(int id) => _repo.DeleteAsync(id);
    }
}
