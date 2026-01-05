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

        [HttpPost]
        public async Task<IActionResult> CreateCommad([FromBody] CreateOperationCommand command) 
        { 
            var newOperationId = await _mediator.Send(command);
            return Ok(newOperationId);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OperationDto>>> GetAllAsync([FromQuery] GetAllOperations query) 
        { 
            var result = await _mediator.Send(query);
            return Ok(result);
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

        [HttpPatch("delete")]
        public async Task<IActionResult> DeleteCommand([FromBody] DeleteOperationCommand command)
        {
            var operationId = await _mediator.Send(command);
            return NoContent();
        }

        [HttpPatch("deactivate")]
        public async Task<IActionResult> DeactivateCommand([FromBody] DeactivateOperationCommand command)
        {
            var operationId = await _mediator.Send(command);
            return NoContent();
        }
    }
}
