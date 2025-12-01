using DataAccessLayer.Commons.EntityAbstractions;

namespace DataAccessLayer.Interfaces.Base
{
    public interface IUnitOfWork
    {
        IGenericRepository<T> Repository<T>() where T : Entity;
        Task<int> SaveChangeAsync();
    }
}
