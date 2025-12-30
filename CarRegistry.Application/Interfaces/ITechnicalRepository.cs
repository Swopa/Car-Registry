using CarRegistry.Domain.Objects;

namespace CarRegistry.Application.Interfaces
{
    public interface ITechnicalRepository
    {
        Task<IReadOnlyList<Technical>> GetAllAsync();
        Task<IReadOnlyList<Technical>> GetAllAsync(int? id, string? color, string? drivingWheelSide, string? fuelType, string? carType);
        Task<Technical> AddAsync(Technical technical);
        Task DeleteAsync(int id);
        Task UpdateTechnical(Technical technical);
        Task<Technical> GetByIdAsync(int id);
        
    }
}
