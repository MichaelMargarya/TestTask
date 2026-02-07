using System;
using System.Collections.Generic;
using System.Text;
using ProductCategoryApi.Domain.Entities;
using ProductCategoryApi.Contracts.Interfaces;


namespace ProductCategoryApi.Contracts.Interfaces
{
    public interface IProductService
    {
      Task<Product> CreateAsync(Product product);
        Task<IEnumerable<Product>> GetAllAsync(int page, int pageSize);
        Task<Product?> GetByIdAsync(int id);
        Task<Product> UpdayeAsync(int id, Product product);
        Task DeleteAsync(int id);

    }
}
