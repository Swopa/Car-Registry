using CarRegistry.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Features.Operations.Commands
{
    public class DeleteOperationCommandHandler : IRequestHandler<DeleteOperationCommand>
    {
        private readonly IOperationRepository _repository;

        public DeleteOperationCommandHandler(IOperationRepository repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(DeleteOperationCommand command, CancellationToken cancellationToken) 
        {
            await _repository.DeleteAsync(command.Id);
            return Unit.Value;
        }
    }
}
