using BusinessLogicLayer.DTOs;
using BusinessLogicLayer.Interfaces.Services.UserServices;
using DataAccessLayer.Models.Users;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Controllers.Abstractions;
using System.Reflection;

namespace PresentationLayer.Controllers.Managers
{
    public class PositionManagementController(IPositionService positionService)
        : CrudController<Position>(positionService)
    {
        protected readonly IPositionService _positionService = positionService;

        public override async Task<IActionResult> GetCreate()
        {
            var entity = new UpsertPositionDTO();
            await SetViewDataForCreateAsync(entity);
            return View(viewCreateName, entity);
        }

        [HttpPost]
        public async Task<IActionResult> CreateWithDto(UpsertPositionDTO entity)
        {
            entity.RollbackRoute = entity.DefaultPermission;
            entity.PositionPermissions = entity.PermissionInputs
                .Where(p => !string.IsNullOrWhiteSpace(p.Selected))
                .Select(p => new PositionPermission
                {
                    PermittedRoute = p.Route,
                    CanWrite = !string.IsNullOrWhiteSpace(p.CanWrite)
                })
                .ToList();

            return await base.PostCreate(entity);
        }

        public override async Task<IActionResult> GetEdit(int id)
        {
            var entity = await _positionService.GetByIdAsync(id);
            if (entity == null)
            {
                return NotFound();
            }

            await SetViewDataForUpdateAsync(entity);
            var dto = new UpsertPositionDTO
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                HourlyRate = entity.HourlyRate,
                DefaultPermission = entity.RollbackRoute,
                PermissionInputs = entity.PositionPermissions.Select(pp => new PermissionInput
                {
                    Route = pp.PermittedRoute,
                    CanWrite = pp.CanWrite ? "on" : string.Empty,
                    Selected = "on"
                }).ToList()
            };

            return View(viewEditName, dto);
        }

        [HttpPost]
        public async Task<IActionResult> EditWithDto(UpsertPositionDTO dto)
        {
            var entity = await _positionService.GetByIdAsync(dto.Id);
            if (entity == null) return NotFound();

            entity.Name = dto.Name;
            entity.Description = dto.Description;
            entity.HourlyRate = dto.HourlyRate;
            entity.RollbackRoute = dto.DefaultPermission;
            entity.PositionPermissions = dto.PermissionInputs
                .Where(p => !string.IsNullOrWhiteSpace(p.Selected))
                .Select(p => new PositionPermission
                {
                    PermittedRoute = p.Route,
                    CanWrite = !string.IsNullOrWhiteSpace(p.CanWrite)
                })
                .ToList();

            return await base.PostEdit(entity);
        }

        protected override Task SetViewDataForCreateAsync(Position? entity = null)
        {
            ViewData["ListController"] = GetAllControllerName();
            return base.SetViewDataForCreateAsync(entity);
        }

        protected override Task SetViewDataForUpdateAsync(Position? entity = null)
        {
            ViewData["ListController"] = GetAllControllerName();
            return base.SetViewDataForUpdateAsync(entity);
        }

        private List<string> GetAllControllerName()
        {
            string[] ignoredControllerName = ["Home", "Menu", "Blog", "Auth", "Dashboard", "ErrorPage"];
            Assembly asm = Assembly.GetExecutingAssembly();
            var controllers = asm.GetTypes()
                    .Where(type => typeof(Controller).IsAssignableFrom(type) && !type.IsAbstract)
                    .Select(type => type.Name.Replace("Controller", ""))
                    .Where(controllerName => !ignoredControllerName.Contains(controllerName));

            return controllers.ToList();
        }
    }
}
