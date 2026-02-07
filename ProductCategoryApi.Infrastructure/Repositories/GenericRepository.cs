using Microsoft.EntityFrameworkCore;
using ProductCategoryApi.Contracts.Interfaces;
using ProductCategoryApi.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductCategoryApi.Infrastructure.Repositories
{
    public class GenericRepository<T> : IRepository<T> where T : class
    {
        private readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task<T> GetByIdAsync(int id) =>
            await _dbSet.FindAsync(id);


        public async Task<IEnumerable<T>> GetAllAsync(int page,int pageSize) =>
            await _dbSet.Skip((page-1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _dbSet.FindAsync(id);
            if(entity!=null)
            {
                _dbSet.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }
    }
}
