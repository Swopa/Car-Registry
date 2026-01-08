using CarRegistry.Application.Dtos;
using CarRegistry.Application.Features.Technicals.CarTypes.Commands;
using CarRegistry.Application.Features.Technicals.CarTypes.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CarRegistry.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarTypeController : Controller
    {
        private readonly IMediator _mediator;

        public CarTypeController(IMediator mediator)
        {
            _mediator = mediator;
        }



        [HttpGet("GetCarType")]
        public async Task<ActionResult<List<CarTypesDto>>> GetCarTypes()
        {
            var result = await _mediator.Send(new GetAllCarTypesQuery());
            return Ok(result);
        }

        [HttpPost("AddCarType")]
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

        [HttpPatch("deleteCarType{id}")]
        public async Task<IActionResult> DeleteCarType(int id)
        {
            var command = new DeleteCarTypeCommand();
            command.SetId(id);
            await _mediator.Send(command);
            return NoContent();
        }
    }
}
