using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace Maintra.Repositories.IRepositories
{
    public interface IRepository<T> where T : class
    {
        Task AddRangeAsync(IEnumerable<T> entity, CancellationToken cancellationToken = default);
        Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);

        void Update(T entity);

        void Delete(T entity);
        void RemoveRange(IEnumerable<T> entity);

        Task<IEnumerable<T>> GetAsync(
            Expression<Func<T, bool>>? expression = null,
            Expression<Func<T, object>>[]? includes = null,
            bool tracked = true,
            CancellationToken cancellationToken = default);

        Task<T?> GetOneAsync(Expression<Func<T, bool>>? expression = null,
            Expression<Func<T, object>>[]? includes = null,
            bool tracked = true,
            CancellationToken cancellationToken = default);

        Task CommitAsync(CancellationToken cancellationToken = default);

    }
}