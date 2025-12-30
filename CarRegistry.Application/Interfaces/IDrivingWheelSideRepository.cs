using CarRegistry.Domain.Objects;

namespace CarRegistry.Application.Interfaces
{
    public interface IDrivingWheelSideRepository
    {
        Task<DrivingWheelSide?> FindByNameAsync(string name);
    }
}
