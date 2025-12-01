using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Data;
using DataAccessLayer.Interfaces.Base;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DataAccessLayer.Implements.Base
{
    public class GenericRepository<T>(ApplicationDbContext dbContext) : IGenericRepository<T> where T : Entity
    {
        protected readonly ApplicationDbContext _dbContext = dbContext;

        #region Get
        // Get All
        public async Task<List<T>> GetAllAsync(
            Expression<Func<T, bool>>? filter = null,
            string[]? includes = null)
        {
            IQueryable<T> query = _dbContext.Set<T>().Where(filter ?? (_ => true));
            if (includes != null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            return await query.AsNoTracking().ToListAsync();
        }

        public IQueryable<T> GetAllQueryable(string[]? includes = null)
        {
            IQueryable<T> query = _dbContext.Set<T>();
            if (includes != null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            return query.AsNoTracking();
        }

        // Get One
        public async Task<T?> GetByIdAsync(int id, string[]? includes = null)
        {
            if (!typeof(BaseEntity).IsAssignableFrom(typeof(T)))
            {
                return null;
            }

            IQueryable<T> query = _dbContext.Set<T>();
            if (includes != null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            return await query.FirstOrDefaultAsync(entity => (entity as BaseEntity)!.Id == id);
        }

        public async Task<T?> GetByConditionAsync(Expression<Func<T, bool>> filter, string[]? includes = null)
        {
            IQueryable<T> query = _dbContext.Set<T>();
            if (includes != null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            return await query.FirstOrDefaultAsync(filter);
        }
        #endregion

        #region Write
        // Write
        public async Task<T> AddAsync(T entity)
        {
            var result = await _dbContext.Set<T>().AddAsync(entity);
            return result.Entity;
        }

        public void Remove(T entity)
        {
            if (entity is AuditableEntity auditableEntity)
            {
                auditableEntity.DeletionDate = DateTime.Now;
                auditableEntity.IsDeleted = true;
                _dbContext.Set<T>().Update(entity);
            }
            else
            {
                _dbContext.Set<T>().Remove(entity);
            }
        }

        public T Update(T entity)
        {
            if (entity is AuditableEntity auditableEntity)
            {
                auditableEntity.ModificationDate = DateTime.Now;
            }

            var result = _dbContext.Set<T>().Update(entity);
            return result.Entity;
        }
        #endregion

        // Others
        public async Task<bool> AnyAsync(Expression<Func<T, bool>>? filter = null)
            => await _dbContext.Set<T>().AnyAsync(filter ?? (_ => true));

        public async Task<int> CountAsync(Expression<Func<T, bool>>? filter = null)
            => await _dbContext.Set<T>().CountAsync(filter ?? (_ => true));
    }
}
