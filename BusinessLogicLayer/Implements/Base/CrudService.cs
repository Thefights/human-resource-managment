using BusinessLogicLayer.Commons.Exceptions;
using BusinessLogicLayer.Interfaces.Base;
using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Interfaces.Base;

namespace BusinessLogicLayer.Implements.Base
{
    public class CrudService<TModel>(
        IUnitOfWork _unitOfWork,
        string[]? includes = null)
            : GetService<TModel>(_unitOfWork, includes),
                ICrudService<TModel>
                    where TModel : BaseEntity
    {
        public virtual async Task CreateAsync(TModel entity)
        {
            await _unitOfWork.Repository<TModel>().AddAsync(entity);
            await _unitOfWork.SaveChangeAsync();
        }

        public virtual async Task UpdateAsync(TModel updatedEntity)
        {
            bool isExist = await _unitOfWork.Repository<TModel>().AnyAsync(entity => entity.Id == updatedEntity.Id);
            if (!isExist)
            {
                throw new DataNotFoundException(typeof(TModel), updatedEntity.Id);
            }

            _unitOfWork.Repository<TModel>().Update(updatedEntity);
            await _unitOfWork.SaveChangeAsync();
        }

        public virtual async Task DeleteAsync(int id)
        {
            var entity = await _unitOfWork.Repository<TModel>().GetByIdAsync(id);
            if (entity == null)
            {
                throw new DataNotFoundException(typeof(TModel), id);
            }

            _unitOfWork.Repository<TModel>().Remove(entity);
            await _unitOfWork.SaveChangeAsync();
        }
    }
}