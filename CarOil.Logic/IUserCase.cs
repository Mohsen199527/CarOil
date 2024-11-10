using CarOil.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarOil.Logic
{
    public interface IUserCase<T> where T : class
    {
        Task AddAsync(T entity);
        Task DeleteAsync(T entity);
        Task UpdateAsync(T entity);
        Task<ICollection<T>> GetAllAsync();
        Task<T> GetAsync(Guid ID);
        bool Add(T entity);
        bool Delete(T entity);
        bool Update(T entity);
        ICollection<T> GetAll();
        T Get(Guid ID);
    }
}
