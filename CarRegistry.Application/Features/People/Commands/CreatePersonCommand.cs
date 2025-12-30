using MediatR;

namespace CarRegistry.Application.Features.People.Commands
{
    public class CreatePersonCommand : IRequest<int>
    {
        public string name { get; set; }

        public string lastName { get; set; }

        public string personalNumber { get; set; }

        public DateTime birthDate { get; set; }
    }
}
