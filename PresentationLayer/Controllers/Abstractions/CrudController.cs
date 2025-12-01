using BusinessLogicLayer.Commons;
using BusinessLogicLayer.Commons.Filters;
using BusinessLogicLayer.Interfaces.Base;
using BusinessLogicLayer.Utils;
using DataAccessLayer.Commons.EntityAbstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.Controllers.Abstractions
{
    [Authorize]
    public abstract class CrudController<T>(ICrudService<T> _crudService, AppConfiguration? _configuration = null)
        : CrudController<T, FilterDTO>(_crudService, _configuration)
            where T : Entity;

    public abstract class CrudController<T, TFilter>(ICrudService<T> _crudService, AppConfiguration? _configuration = null)
        : GetController<T, TFilter>(_crudService)
            where T : Entity
            where TFilter : FilterDTO
    {
        protected readonly string viewCreateName = "Create";
        protected readonly string viewEditName = "Edit";

        [HttpGet("[controller]/Create")]
        public virtual async Task<IActionResult> GetCreate()
        {
            await this.SetViewDataForCreateAsync();
            return View(viewCreateName);
        }

        [HttpPost("[controller]/Create")]
        public virtual async Task<IActionResult> PostCreate(T entity, IFormFile? file = null)
        {
            if (file != null && _configuration != null && entity is IHasImage hasImage)
            {
                hasImage.Image = await ImageUtil.SaveImageAsync(_configuration, file);
                ModelState.Remove(nameof(hasImage.Image));
            }

            if (!ModelState.IsValid)
            {
                await this.SetViewDataForCreateAsync(entity);
                return View(viewCreateName, entity);
            }

            await _crudService.CreateAsync(entity);
            TempData["success"] = $"{typeof(T).Name} created successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet("[controller]/Edit/{id}")]
        public virtual async Task<IActionResult> GetEdit(int id)
        {
            var entity = await _crudService.GetByIdAsync(id);
            await this.SetViewDataForUpdateAsync(entity);
            return View(viewEditName, entity);
        }

        [HttpPost("[controller]/Edit")]
        public virtual async Task<IActionResult> PostEdit(T entity, IFormFile? file = null)
        {
            if (entity is IHasImage hasImage)
            {
                if (file != null && _configuration != null)
                {
                    hasImage.Image = await ImageUtil.SaveImageAsync(_configuration, file);
                    ModelState.Remove(nameof(hasImage.Image));
                }
                else if (!string.IsNullOrWhiteSpace(hasImage.Image))
                {
                    ModelState.Remove(nameof(hasImage.Image));
                }
            }

            if (!ModelState.IsValid)
            {
                await this.SetViewDataForUpdateAsync(entity);
                return View(viewEditName, entity);
            }

            await _crudService.UpdateAsync(entity);
            TempData["success"] = $"{typeof(T).Name} updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public virtual async Task<IActionResult> Delete(int id)
        {
            await _crudService.DeleteAsync(id);
            TempData["success"] = $"{typeof(T).Name} deleted successfully.";

            return RedirectToAction(nameof(Index));
        }

        protected virtual Task SetViewDataForCreateAsync(T? entity = null) => Task.CompletedTask;
        protected virtual Task SetViewDataForUpdateAsync(T? entity = null) => Task.CompletedTask;
    }
}
