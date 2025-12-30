using CarRegistry.Application.Dtos;
using MediatR;

namespace CarRegistry.Application.Features.Operations.Commands
{
    public class UpdateOperationCommand : IRequest
    {
        public int OperationId { get; set; }
        public OperationUpdateDto UpdateDto { get; set; }
    }
}
