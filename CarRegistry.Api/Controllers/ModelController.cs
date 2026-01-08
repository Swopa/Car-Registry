using CarRegistry.Application.Dtos;
using CarRegistry.Application.Features.Technicals.Models.Commands;
using CarRegistry.Application.Features.Technicals.Models.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CarRegistry.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ModelController : Controller
    {
        private readonly IMediator _mediator;

        public ModelController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetModels")]
        public async Task<ActionResult<List<ModelDto>>> GetModels()
        {
            var result = await _mediator.Send(new GetAllModelsQuery());
            return Ok(result);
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

        [HttpPatch("deleteModel{id}")]
        public async Task<IActionResult> DeleteModel(int id)
        {
            var command = new DeleteModelCommand();
            command.SetId(id);
            await _mediator.Send(command);
            return NoContent();
        }
    }
}
