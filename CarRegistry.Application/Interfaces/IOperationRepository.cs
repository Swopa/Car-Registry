using CarRegistry.Domain.Enums;
using CarRegistry.Domain.Objects;

namespace CarRegistry.Application.Interfaces
{
    public interface IOperationRepository
    {
        Task<Operation> AddAsync(Operation operation);

        Task<IReadOnlyList<Operation>> GetAllAsync(
                string? vinCode,
                string? operationType,
                DateOnly? creationDate,
                int? releaseYear,

                int? personId,
                string? personalNumber,
                string? personName,
                string? personLastName,

                string? mark,
                string? model,
                string? colorName,
                string? carType,
                string? fuelType,
                string? steeringWheelSide,
                int pageNumber,
                int pageSize
            );

        Task<Operation> GetByIdAsync(int id);

        Task UpdateAsync(Operation operation);

        Task<Operation?> GetFullOperationByIdAsync(int id);

        Task<bool> DoesOperationExistAsync(string vinCode, int personId, OperationTypes operationTypeId);

        Task DeactivateAsync(int id);
        Task DeleteAsync(int id);
    }
}
