using MediatR;

namespace CarRegistry.Application.Features.Technicals.Colors.Commands
{
    public class CreateColorCommand : IRequest
    {
        public string Type { get; set; }
    }
}
