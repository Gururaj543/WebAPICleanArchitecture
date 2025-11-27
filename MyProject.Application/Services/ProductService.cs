using MyProject.Application.Interfaces;
using MyProject.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace MyProject.Application.Services
{
    public class ProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public Task<List<Product>> GetAllAsync() => _repository.GetAllAsync();
        public Task<Product> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
        public Task AddAsync(Product product) => _repository.AddAsync(product);
        public Task UpdateAsync(Product product) => _repository.UpdateAsync(product);
        public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
    }
}
