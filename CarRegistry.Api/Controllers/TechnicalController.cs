using CarRegistry.Application.Dtos;
using CarRegistry.Application.Features.Technicals.CarTypes.Commands;
using CarRegistry.Application.Features.Technicals.Colors.Commands;
using CarRegistry.Application.Features.Technicals.Marks;
using CarRegistry.Application.Features.Technicals.Models;
using CarRegistry.Application.Features.Technicals.Queries;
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

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TechnicalDto>>> GetAllTechnicals([FromQuery] GetAllTechnicalQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost("color")]
        public async Task<IActionResult> CreateColor([FromBody] CreateColorCommand command)
        {
            await _mediator.Send(command);
            return Ok();
        }

        [HttpPut("color{id}")]
        public async Task<IActionResult> UpdateColor(int id, [FromBody] UpdateColorCommand command)
        {
            command.SetId(id);

            await _mediator.Send(command);

            return NoContent();
        }

        [HttpPost("CarType")]
        public async Task<IActionResult> AddCarType([FromBody] CreateCarTypesCommand command)
        {
            await _mediator.Send(command);
            return Ok();
        }

        [HttpPost("Mark")]
        public async Task<IActionResult> AddMarkType([FromBody] CreateMarkCommand command)
        {
            await _mediator.Send(command);
            return Ok();
        }

        [HttpPost("Model")]
        public async Task<IActionResult> AddModelType([FromBody] CreateModelCommand command)
        {
            await _mediator.Send(command);
            return Ok();
        }

    }
}
