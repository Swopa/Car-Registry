using CarRegistry.Application.Dtos;
using MediatR;

namespace CarRegistry.Application.Features.Operations.Queries
{
    public record GetAllOperations(string? vinCode,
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
                string? steeringWheelSide) : IRequest<List<OperationDto>>;
}
