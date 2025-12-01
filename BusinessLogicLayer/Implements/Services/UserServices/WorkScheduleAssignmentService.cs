using BusinessLogicLayer.Implements.Base;
using BusinessLogicLayer.Interfaces.Services.UserServices;
using DataAccessLayer.Interfaces.Base;
using DataAccessLayer.Models.UserAttendances;

namespace BusinessLogicLayer.Implements.Services.UserServices
{
    public class WorkScheduleAssignmentService(IUnitOfWork _unitOfWork)
        : CrudService<WorkScheduleAssignment>(_unitOfWork, ["User", "WorkSchedule"]), IWorkScheduleAssignmentService
    {
        public async Task<int> DeleteByWorkScheduleIdAsync(int workScheduleId)
        {
            var assignmentRepo = _unitOfWork.Repository<WorkScheduleAssignment>();

            var assignmentsToDelete = await assignmentRepo
                .GetAllAsync(a => a.WorkScheduleId == workScheduleId);

            if (assignmentsToDelete.Any())
            {
                foreach (var assignment in assignmentsToDelete)
                {
                    assignmentRepo.Remove(assignment);
                }

                await _unitOfWork.SaveChangeAsync();
                return assignmentsToDelete.Count;
            }

            return 0;
        }
    }
}
