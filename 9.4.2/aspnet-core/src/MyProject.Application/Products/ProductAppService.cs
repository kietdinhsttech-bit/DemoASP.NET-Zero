using Abp.Application.Services;
using Abp.Domain.Repositories;
using MyProject.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyProject.Products
{
    public class ProductAppService:ApplicationService
    {
        private readonly IRepository<Product, int> _productRepository;
        public ProductAppService(IRepository<Product, int> productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<List<Product>> getAllAsync()
        {
            return await _productRepository.GetAllListAsync();
        }
        public async Task CreatAsync(String name, decimal price)
        {
            await _productRepository.InsertAsync(new Product { Name = name , Price = price });
        }
        public async Task DeleteAsync(int id) 
        { 
            await _productRepository.DeleteAsync(id);
        }

    }
}
