using Dreams.HR.DAL.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dreams.HR.BLL.Interfaces
{
    public interface IGenericRepository<T>
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetAsync(int id);
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);

    }
}
