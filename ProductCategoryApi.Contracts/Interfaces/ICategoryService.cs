using System;
using System.Collections.Generic;
using System.Text;
using ProductCategoryApi.Domain.Entities;

namespace ProductCategoryApi.Contracts.Interfaces
{
    public interface ICategoryService
    {
        Task<Category> CreateAsync(Category category);
        Task<IEnumerable<Category>> GetAllAsync(int page, int pageSize);
        Task<Category?> GetByIdAsync(int id);

        Task<Category> UpdateAsync(int id ,Category category);
        Task DeleteAsync(int id);

    }
}
