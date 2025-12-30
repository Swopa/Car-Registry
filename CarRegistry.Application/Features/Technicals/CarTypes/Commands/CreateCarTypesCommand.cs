using MediatR;

namespace CarRegistry.Application.Features.Technicals.CarTypes.Commands
{
    public class CreateCarTypesCommand : IRequest
    {
        public string Type { get; set; }
    }
}
