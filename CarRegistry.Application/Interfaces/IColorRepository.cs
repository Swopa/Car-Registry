using CarRegistry.Domain.Objects;

namespace CarRegistry.Application.Interfaces
{
    public interface IColorRepository
    {
        Task<Color> AddAsync(Color color);
        Task<IReadOnlyList<Color>> GetAllAsync();
        Task<Color?> FindByNameAsync(string name);
        Task<Color> GetByIdAsync(int id);
        Task UpdateColorAsync(Color color);
        Task<Color> FindOrCreateByNameAsync(string name);
        Task DeleteAsync(int id);

    }
}
