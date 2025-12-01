using BusinessLogicLayer.Commons.Filters;
using BusinessLogicLayer.Interfaces.Base;
using DataAccessLayer.Commons.EntityAbstractions;
using Gridify;
using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.Controllers.Abstractions
{
    public abstract class GetController<T>(IGetService<T> _getService) : GetController<T, FilterDTO>(_getService) where T : Entity;

    public abstract class GetController<T, TFilter>(IGetService<T> _getService) : Controller
        where T : Entity
        where TFilter : FilterDTO
    {
        public virtual async Task<IActionResult> Index([FromQuery] TFilter filterDTO)
        {
            filterDTO.Page = Math.Max(filterDTO.Page, 1);
            var paging = await _getService.GetAllPaginatedAsync(filterDTO);
            await SetViewDataForGetAllAsync(paging, filterDTO);
            return View(paging.Data);
        }

        public virtual async Task<IActionResult> Details(int id)
        {
            var entity = await _getService.GetByIdAsync(id);
            return View(entity);
        }

        protected virtual Task SetViewDataForGetAllAsync(Paging<T> paging, TFilter filterDTO)
        {
            ViewData["Page"] = filterDTO.Page;
            ViewData["PageSize"] = filterDTO.PageSize;
            ViewData["TotalCount"] = paging.Count;
            ViewData["EndPage"] = filterDTO.PageSize <= 0
                ? 1
                : (int)Math.Ceiling((double)paging.Count / filterDTO.PageSize);

            foreach (var viewData in filterDTO.ViewDataDictionary)
            {
                ViewData[viewData.Key] = viewData.Value;
            }

            return Task.CompletedTask;
        }
    }
}
