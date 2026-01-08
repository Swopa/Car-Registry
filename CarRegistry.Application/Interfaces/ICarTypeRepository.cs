using CarRegistry.Domain.Objects;

namespace CarRegistry.Application.Interfaces
{
    public interface ICarTypeRepository
    {
        Task<CarType> AddAsync(CarType type);
        Task<IReadOnlyList<CarType>> GetAllAsync();
        Task<CarType?> FindByNameAsync(string name);
        Task UpdateCarTypeAsync(CarType carType);
        Task<CarType> GetByIdAsync(int id);

        Task<CarType> FindOrCreateByNameAsync(string type);
        Task DeleteAsync(int id);
    }
}
