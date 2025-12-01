using BusinessLogicLayer.Implements.Base;
using BusinessLogicLayer.Interfaces.Services;
using BusinessLogicLayer.Interfaces.Services.UserServices;
using DataAccessLayer.Interfaces.Base;
using DataAccessLayer.Models.UserAttendances;

namespace BusinessLogicLayer.Implements.Services.UserServices
{
    public class WorkRegisterService : CrudService<WorkSchedule>, IWorkRegister
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public WorkRegisterService(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUser)
            : base(unitOfWork, new[] { "Shift", "User" })
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task CreateWorkScheduleAsync(DateOnly workDate, int shiftId)
        {
            var shift = await _unitOfWork.Repository<Shift>()
                .GetByIdAsync(shiftId);
            if (shift == null)
                throw new ArgumentException("No shift founded!.");
            var isExist = await _unitOfWork.Repository<WorkSchedule>()
                .AnyAsync(w =>
                    w.UserId == _currentUser.UserId &&
                    w.WorkDate == workDate &&
                    w.ShiftId == shiftId);
            if (isExist)
                throw new InvalidOperationException("You already register this shift!");
            var workSchedule = new WorkSchedule
            {
                UserId = _currentUser.UserId,
                WorkDate = workDate,
                ShiftId = shiftId,
                CreatedAt = DateTime.Now,
            };
            await _unitOfWork.Repository<WorkSchedule>().AddAsync(workSchedule);
            await _unitOfWork.SaveChangeAsync();
            var assign = new WorkScheduleAssignment
            {
                WorkScheduleId = workSchedule.Id,
                AssignById = _currentUser.UserId,
                CreatedAt = DateTime.Now,
            };
            await _unitOfWork.Repository<WorkScheduleAssignment>().AddAsync(assign);
            await _unitOfWork.SaveChangeAsync();
        }
        public async Task DeleteWorkScheduleAsync(int workScheduleId)
        {
            var workSchedule = await _unitOfWork.Repository<WorkSchedule>().GetByIdAsync(workScheduleId);
            if (workSchedule == null)
                throw new InvalidOperationException("Work schedule not found.");
            if (workSchedule.UserId != _currentUser.UserId)
                throw new UnauthorizedAccessException("You can only delete your own work schedule!");
            var assignmentRepo = _unitOfWork.Repository<WorkScheduleAssignment>();
            var assignments = await assignmentRepo.GetAllAsync(a => a.WorkScheduleId == workScheduleId);
            foreach (var assignment in assignments)
                assignmentRepo.Remove(assignment);
            _unitOfWork.Repository<WorkSchedule>().Remove(workSchedule);
            await _unitOfWork.SaveChangeAsync();
        }
    }
}
