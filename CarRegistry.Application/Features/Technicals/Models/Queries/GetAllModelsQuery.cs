using CarRegistry.Application.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Features.Technicals.Models.Queries
{
    public record GetAllModelsQuery() : IRequest<List<ModelDto>>;
}
