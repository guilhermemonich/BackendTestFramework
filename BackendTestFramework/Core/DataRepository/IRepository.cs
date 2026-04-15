using System.Linq.Expressions;

namespace BackendTestFramework.Core.DataRepository
{
    public interface IRepository<T>
    {
        public T? GetById(params object[] id);

        public Task<T?> GetByIdAsync(params object[] id);

        public void Create(T entity);

        public void AddRange(IEnumerable<T> entity);

        public Task AddRangeAsync(IEnumerable<T> entity);

        public void DeleteIfExists(object id);

        public void Delete(object id);

        public void Delete(T entityToDelete);

        public void DeleteRange(Func<T, bool> predicate);

        public void DeleteRange(IEnumerable<T> entities);

        public void Update(T entityToUpdate);

        public void UpdateRange(IEnumerable<T> entities);

        Task<IEnumerable<T>> Get(Expression<Func<T, bool>>? filter = null,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
            string includeProperties = "");

        IQueryable<T> Query();
        IQueryable<T> QueryWithTracking();
        void Detach();
        void DetachEntity();
    }
}