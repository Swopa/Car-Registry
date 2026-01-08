using CarRegistry.Application.Dtos;
using CarRegistry.Application.Features.Technicals.Marks.Commands;
using CarRegistry.Application.Features.Technicals.Marks.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CarRegistry.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MarkController : Controller
    {
        private readonly IMediator _mediator;

        public MarkController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetMarks")]
        public async Task<ActionResult<List<MarkDto>>> GetMarks()
        {
            var result = await _mediator.Send(new GetAllMarksQuery());
            return Ok(result);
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

        [HttpPatch("deleteMark{id}")]
        public async Task<IActionResult> DeleteMark(int id)
        {
            var command = new DeleteMarkCommand();
            command.SetId(id);
            await _mediator.Send(command);
            return NoContent();
        }
    }
}
