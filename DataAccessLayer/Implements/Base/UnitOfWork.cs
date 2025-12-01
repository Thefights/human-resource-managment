using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Data;
using DataAccessLayer.Interfaces.Base;

namespace DataAccessLayer.Implements.Base
{
    public class UnitOfWork(ApplicationDbContext dbContext)
            : IUnitOfWork
    {
        private readonly ApplicationDbContext _dbContext = dbContext;
        private readonly Dictionary<Type, dynamic> _repositories = [];

        public IGenericRepository<T> Repository<T>() where T : Entity
        {
            var entityType = typeof(T);
            if (_repositories.TryGetValue(entityType, out dynamic? repository))
            {
                return repository;
            }

            var newRepository = Activator.CreateInstance(typeof(GenericRepository<>).MakeGenericType(typeof(T)), _dbContext);

            if (newRepository == null)
                throw new NullReferenceException("Repository should not be null");

            _repositories.Add(entityType, newRepository);

            return (IGenericRepository<T>)newRepository;
        }

        public async Task<int> SaveChangeAsync()
        {
            return await _dbContext.SaveChangesAsync();
        }
    }
}
