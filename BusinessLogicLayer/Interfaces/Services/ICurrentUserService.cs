namespace BusinessLogicLayer.Interfaces.Services
{
    public interface ICurrentUserService
    {
        int UserId { get; }

        string PositionName { get; }

        bool IsAuthenticated { get; }
    }
}
