using ProductCategoryApi.Contracts.Interfaces;
using ProductCategoryApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace ProductCategoryApi.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IRepository<Category> _repository;

        public CategoryService(IRepository<Category> repository)
        {
            _repository = repository;
        }

        public async Task<Category> CreateAsync(Category category)
        {
            await _repository.AddAsync(category);
            return category;
        }

        public async Task<IEnumerable<Category>> GetAllAsync(int page,int pageSize)
        {
            return await _repository.GetAllAsync(page, pageSize);
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Category> UpdateAsync(int id, Category category)
        {
            await _repository.UpdateAsync(category);
            return category;

        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

    }
}
