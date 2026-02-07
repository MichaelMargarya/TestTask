using System;
using System.Collections.Generic;
using System.Text;
using ProductCategoryApi.Contracts.Interfaces;
using ProductCategoryApi.Domain.Entities;
using ProductCategoryApi.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace ProductCategoryApi.Application.Services
{
    public class ProductService : IProductService
    {

        public readonly IRepository<Product> _repository;
        public ProductService(IRepository<Product> repository)
        {
            _repository = repository;
        }

        public async Task<Product> CreateAsync(Product product)
        {
            await _repository.AddAsync(product);
            return product;
        }

        public async Task DeleteAsync(int id)
        {
            _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<Product>> GetAllAsync(int page, int pageSize)
        {
              return await _repository.GetAllAsync(page, pageSize);                      
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Product> UpdayeAsync(int id, Product product)
        {
            await _repository.UpdateAsync(product);
            return product;
        }
    }
}
