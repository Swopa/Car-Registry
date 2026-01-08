using CarRegistry.Application.Dtos;
using CarRegistry.Application.Features.Operations.Commands;
using CarRegistry.Application.Features.Technicals.CarTypes.Commands;
using CarRegistry.Application.Features.Technicals.CarTypes.Queries;
using CarRegistry.Application.Features.Technicals.Colors.Commands;
using CarRegistry.Application.Features.Technicals.Colors.Queries;
using CarRegistry.Application.Features.Technicals.Marks.Commands;
using CarRegistry.Application.Features.Technicals.Marks.Queries;
using CarRegistry.Application.Features.Technicals.Models.Commands;
using CarRegistry.Application.Features.Technicals.Models.Queries;
using CarRegistry.Domain.Objects;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CarRegistry.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TechnicalController : Controller
    {
        private readonly IMediator _mediator;

        public TechnicalController(IMediator mediator)
        {
            _mediator = mediator;
        }

        

       

       

        

    }
}
