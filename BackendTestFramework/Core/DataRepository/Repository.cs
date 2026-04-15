using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace BackendTestFramework.Core.DataRepository
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly DbContext DbContext;
        private readonly DbSet<T> _dbSet;

        public Repository(DbContext dbContext)
        {
            DbContext = dbContext;
            _dbSet = dbContext.Set<T>();
        }

        public virtual T? GetById(params object[] id)
        {
            return _dbSet.Find(id);
        }

        public async Task<T?> GetByIdAsync(params object[] id)
        {
            return await _dbSet.FindAsync(id);
        }

        public virtual void Create(T entity)
        {
            _dbSet.Add(entity);
        }

        public virtual void AddRange(IEnumerable<T> entity)
        {
            _dbSet.AddRange(entity);
        }

        public Task AddRangeAsync(IEnumerable<T> entity)
        {
            return _dbSet.AddRangeAsync(entity);
        }

        public virtual void DeleteIfExists(object id)
        {
            var entityToDelete = _dbSet.Find(id);
            if (entityToDelete != null)
                Delete(entityToDelete);
        }

        public virtual void Delete(object id)
        {
            var entityToDelete = _dbSet.Find(id);
            Delete(entityToDelete);
        }

        public virtual void Delete(T entityToDelete)
        {
            if (DbContext.Entry(entityToDelete).State == EntityState.Detached) _dbSet.Attach(entityToDelete);
            _dbSet.Remove(entityToDelete);
        }

        public virtual void DeleteRange(Func<T, bool> predicate)
        {
            var entityListToDelete = _dbSet.Where(predicate).ToList();
            _dbSet.RemoveRange(entityListToDelete);
        }

        public void DeleteRange(IEnumerable<T> entities)
        {
            _dbSet.RemoveRange(entities);
        }

        public virtual void Update(T entityToUpdate)
        {
            _dbSet.Attach(entityToUpdate);
            DbContext.Entry(entityToUpdate).State = EntityState.Modified;
        }

        public virtual void UpdateRange(IEnumerable<T> entities)
        {
            _dbSet.AttachRange(entities);
            foreach (var entity in entities)
                DbContext.Entry(entity).State = EntityState.Modified;
        }

        public async Task<IEnumerable<T>> Get(
            Expression<Func<T, bool>>? filter = null,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
            string includeProperties = "")
        {
            var query = _dbSet.AsNoTracking();

            if (filter != null)
            {
                query = query.Where(filter);
            }

            foreach (var includeProperty in includeProperties.Split
                         (new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }

            return orderBy != null ? await orderBy(query).ToListAsync() : (IEnumerable<T>)await query.ToListAsync();
        }

        public IQueryable<T> Query()
        {
            return _dbSet.AsQueryable().AsNoTracking();
        }

        public IQueryable<T> QueryWithTracking()
        {
            return _dbSet.AsQueryable();
        }

        public void Detach()
        {
            foreach (var entity in DbContext.ChangeTracker.Entries())
            {
                entity.State = EntityState.Detached;
            }
        }

        public void DetachEntity()
        {
            foreach (var entry in DbContext.ChangeTracker.Entries())
            {
                if (entry.Entity.GetType() == typeof(T))
                    entry.State = EntityState.Detached;
            }
        }
    }
}