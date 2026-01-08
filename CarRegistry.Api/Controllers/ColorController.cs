using CarRegistry.Application.Dtos;
using CarRegistry.Application.Features.Technicals.Colors.Commands;
using CarRegistry.Application.Features.Technicals.Colors.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CarRegistry.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ColorController : Controller
    {
        private readonly IMediator _mediator;

        public ColorController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetColors")]
        public async Task<ActionResult<List<ColorDto>>> GetColors()
        {
            var result = await _mediator.Send(new GetAllColorsQuery());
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

        [HttpPatch("deleteColor{id}")]
        public async Task<IActionResult> DeleteColor(int id)
        {
            var command = new DeleteColorCommand();
            command.SetId(id);
            await _mediator.Send(command);
            return NoContent();
        }
    }
}
