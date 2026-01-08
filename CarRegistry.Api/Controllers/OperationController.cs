using CarRegistry.Application.Dtos;
using CarRegistry.Application.Features.Operations.Commands;
using CarRegistry.Application.Features.Operations.Queries;
using CarRegistry.Application.Features.People.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CarRegistry.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OperationController : Controller
    {
        private readonly IMediator _mediator;

        public OperationController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OperationGetDto>>> GetByIdAsync([FromQuery] GetAllOperations query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OperationDto>> GetByIdAsync(int id)
        {
            var query = new GetOperationByIdQuery();
            query.SetId(id);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCommad([FromBody] CreateOperationCommand command) 
        { 
            var newOperationId = await _mediator.Send(command);
            return Ok(newOperationId);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateOperation(int id, [FromBody] OperationUpdateDto updateDto) 
        {
            var commad = new UpdateOperationCommand
            {
                OperationId = id,
                UpdateDto = updateDto
            };

            await _mediator.Send(commad);
            return NoContent();
        }

        [HttpPatch("delete{id}")]
        public async Task<IActionResult> DeleteCommand(int id )
        {
            var command = new DeleteOperationCommand();
            command.SetId(id);
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpPatch("deactivate{id}")]
        public async Task<IActionResult> DeactivateCommand(int id)
        {
            var command = new DeactivateOperationCommand();
            command.SetId(id);
            await _mediator.Send(command);
            return NoContent();
        }
    }
}
