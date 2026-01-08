using CarRegistry.Application.Dtos;
using MediatR;

namespace CarRegistry.Application.Features.Technicals.Colors.Queries
{
    public record GetAllColorsQuery() : IRequest<List<ColorDto>>;
}
