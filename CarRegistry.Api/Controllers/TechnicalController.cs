using CarRegistry.Application.Dtos;
using CarRegistry.Application.Features.Technicals.CarTypes.Commands;
using CarRegistry.Application.Features.Technicals.Colors.Commands;
using CarRegistry.Application.Features.Technicals.Marks.Commands;
using CarRegistry.Application.Features.Technicals.Models.Commands;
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

        [HttpPut("CarType{id}")]
        public async Task<IActionResult> UpdateCarType(int id, [FromBody] UpdateCarTypeCommand command)
        {
            command.SetId(id);

            await _mediator.Send(command);

            return NoContent();
        }

        [HttpPost("Mark")]
        public async Task<IActionResult> AddMarkType([FromBody] CreateMarkCommand command)
        {
            await _mediator.Send(command);
            return Ok();
        }

        [HttpPut("Mark{id}")]
        public async Task<IActionResult> UpdateMark(int id, [FromBody] UpdateMarkCommand command)
        {
            command.SetId(id);

            await _mediator.Send(command);

            return NoContent();
        }

        [HttpPost("Model")]
        public async Task<IActionResult> AddModelType([FromBody] CreateModelCommand command)
        {
            await _mediator.Send(command);
            return Ok();
        }

        [HttpPut("Model{id}")]
        public async Task<IActionResult> UpdateModel(int id, [FromBody] UpdateModelCommand command)
        {
            command.SetId(id);

            await _mediator.Send(command);

            return NoContent();
        }


    }
}
