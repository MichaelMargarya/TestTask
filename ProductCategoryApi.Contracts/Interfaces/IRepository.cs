using System;
using System.Collections.Generic;
using System.Text;

namespace ProductCategoryApi.Contracts.Interfaces
{
    public interface IRepository<T> where T:class
    {
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync(int page, int pageSize);
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);

        Task DeleteAsync(int id);
    }

}
