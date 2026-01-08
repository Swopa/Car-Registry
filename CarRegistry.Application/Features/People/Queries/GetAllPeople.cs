using CarRegistry.Application.Dtos;
using MediatR;

namespace CarRegistry.Application.Features.People.Queries
{
    public record GetAllPeopleQuery(int? id, string? name, string? lastName, string? personalNumber, int pageNumber = 1, int pageSize = 10) : IRequest<List<PersonDto>>;
}
