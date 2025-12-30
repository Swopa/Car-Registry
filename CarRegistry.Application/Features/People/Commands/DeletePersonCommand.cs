using MediatR;

namespace CarRegistry.Application.Features.People.Commands
{
    public class DeletePersonCommand : IRequest
    {
        public int id { get; set; }
    }
}
