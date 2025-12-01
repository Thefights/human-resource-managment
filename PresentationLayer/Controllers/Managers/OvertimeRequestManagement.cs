using BusinessLogicLayer.Interfaces.Services;
using DataAccessLayer.Commons.Enums;
using DataAccessLayer.Models.UserAttendances;
using Microsoft.AspNetCore.Mvc.Rendering;
using PresentationLayer.Controllers.Abstractions;

namespace PresentationLayer.Controllers.Managers
{
    public class OvertimeRequestManagement(IOTService service) : CrudController<OvertimeRequest>(service)
    {
        protected override Task SetViewDataForUpdateAsync(OvertimeRequest? entity = null)
        {
            var overtimeRequestStatusList = Enum.GetValues(typeof(OvertimeRequestStatusEnum))
                .Cast<OvertimeRequestStatusEnum>()
                .Select(g => new SelectListItem
                {
                    Value = ((int)g).ToString(),
                    Text = g.ToString()
                }).ToList();

            ViewData["OvertimeRequestStatus"] = new SelectList(overtimeRequestStatusList, "Value", "Text", entity?.OvertimeStatus.ToString());

            return base.SetViewDataForUpdateAsync(entity);
        }
    }
}
