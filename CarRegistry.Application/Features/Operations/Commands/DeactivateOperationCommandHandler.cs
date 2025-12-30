using CarRegistry.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Features.Operations.Commands
{
    public class DeactivateOperationCommandHandler : IRequestHandler<DeactivateOperationCommand>
    {
        private readonly IOperationRepository _repository;

        public DeactivateOperationCommandHandler(IOperationRepository repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(DeactivateOperationCommand command, CancellationToken cancellationToken)
        {
            await _repository.DeactivateAsync(command.Id);
            return Unit.Value;
        }
    }
}
