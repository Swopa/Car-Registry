using CarRegistry.Application.Dtos;
using CarRegistry.Application.Features.Operations.Queries;
using CarRegistry.Application.Features.People.Commands;
using CarRegistry.Application.Features.People.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CarRegistry.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonController : Controller
    {
        private readonly IMediator _mediator;

        public PersonController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PersonDto>>> GetAllPeople([FromQuery] GetAllPeopleQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PersonDto>> GetByIdAsync(int id)
        {
            var query = new GetPersonByIdQuery();
            query.SetId(id);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCommand([FromBody] CreatePersonCommand command)
        {
            var newPersonId = await _mediator.Send(command);
            return Ok(newPersonId);
        }

        [HttpPatch("delete")]
        public async Task<IActionResult> DeleteCommand(int id)
        {
            var command = new DeletePersonCommand();
            command.SetId(id);
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePerson(int id, [FromBody] UpdatePersonCommand command)
        {
            command.SetId(id);

            await _mediator.Send(command);

            return NoContent();
        }
    }
}
