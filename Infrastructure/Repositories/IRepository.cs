using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<List<T>> GetAllAsync();

        Task<T?> GetByIdAsync(int id);

        Task AddAsync(T entity);


        Task DeleteAsync(T entity);
        Task SaveChangesAsync();
        Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate);
    }
}
