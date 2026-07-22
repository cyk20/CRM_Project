using CRM.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace CRM.DataAccess.Repository
{
    public interface IRepository<T> where T : BaseEntity
    {
        Task<T?> GetByIdAsync(int id);
        Task<List<T>> GetAllAsync();
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
        Task<int> SaveChangesAsync();
    }
}
