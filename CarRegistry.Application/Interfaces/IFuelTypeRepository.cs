using CarRegistry.Domain.Objects;

namespace CarRegistry.Application.Interfaces
{
    public interface IFuelTypeRepository
    {
        Task<FuelType?> FindByNameAsync(string name);
    }
}
