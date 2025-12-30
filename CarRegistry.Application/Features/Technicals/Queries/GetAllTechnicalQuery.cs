using CarRegistry.Application.Dtos;
using MediatR;

namespace CarRegistry.Application.Features.Technicals.Queries
{
    public record GetAllTechnicalQuery(int? id, string? color, string? drivingWheelSide, string? fuelType, string? carType) : IRequest<List<TechnicalDto>>;
}
