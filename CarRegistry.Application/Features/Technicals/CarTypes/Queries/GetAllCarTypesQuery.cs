using CarRegistry.Application.Dtos;
using CarRegistry.Domain.Objects;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Features.Technicals.CarTypes.Queries
{
    public record GetAllCarTypesQuery : IRequest<List<CarTypesDto>>;
}
