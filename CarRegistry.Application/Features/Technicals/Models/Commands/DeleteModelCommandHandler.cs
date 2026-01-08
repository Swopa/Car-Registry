using CarRegistry.Application.Features.Operations.Commands;
using CarRegistry.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Features.Technicals.Models.Commands
{
    public class DeleteModelCommandHandler : IRequestHandler<DeleteModelCommand>
    {
        private readonly IModelRepository _modelRepository;

        public DeleteModelCommandHandler(IModelRepository modelRepository)
        {
            _modelRepository = modelRepository;
        }

        public async Task<Unit> Handle(DeleteModelCommand command, CancellationToken cancellationToken)
        {
            await _modelRepository.DeleteAsync(command.Id);
            return Unit.Value;
        }
    }
}
