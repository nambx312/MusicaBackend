using System.Linq.Expressions;

namespace Musica.Application.Interfaces.Other
{
    public interface IGenericRepository<T> where T : class
    {
        #region Basic CRUD

        Task<T?> GetByIdAsync(
            object id,
            CancellationToken ct = default,
            params Expression<Func<T, object>>[] includes);

        Task<TResult?> GetByIdAsync<TResult>(
            object id,
            CancellationToken ct = default);

        Task<IEnumerable<T>> GetAllAsync(
            Expression<Func<T, bool>>? predicate = null,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
            CancellationToken ct = default,
            params Expression<Func<T, object>>[] includes);

        Task<List<TResult>> GetAllAsync<TResult>(
            Expression<Func<T, bool>>? predicate,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
            CancellationToken ct = default);

        Task<T> AddAsync(T entity, CancellationToken ct = default);
        Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities, CancellationToken ct = default);

        Task<T> UpdateAsync(T entity, CancellationToken ct = default);

        Task<bool> DeleteAsync(object id, CancellationToken ct = default);
        Task<bool> DeleteAsync(T entity, CancellationToken ct = default);
        Task DeleteRangeAsync(IEnumerable<T> entities, CancellationToken ct = default);
        Task<int> DeleteQueryAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);

        #endregion

        #region Advanced Query

        Task<T?> FirstOrDefaultAsync(
            Expression<Func<T, bool>> predicate,
            CancellationToken ct = default,
            params Expression<Func<T, object>>[] includes);

        Task<IEnumerable<T>> FindAsync(
            Expression<Func<T, bool>> predicate,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
            int? skip = null,
            int? take = null,
            CancellationToken ct = default,
            params Expression<Func<T, object>>[] includes);

        Task<List<TResult>> FindAsync<TResult>(
            Expression<Func<T, bool>> predicate,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
            int? skip = null,
            int? take = null,
            CancellationToken ct = default);

        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);

        Task<long> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default);

        #endregion
    }
}
