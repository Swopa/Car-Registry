using CarRegistry.Application.Features.Operations.Commands;
using CarRegistry.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Features.Technicals.Colors.Commands
{
    public class DeleteColorCommandHandler : IRequestHandler<DeleteColorCommand>
    {
        private readonly IColorRepository _colorRepository;

        public DeleteColorCommandHandler(IColorRepository colorRepository)
        {
            _colorRepository = colorRepository;
        }

        public async Task<Unit> Handle(DeleteColorCommand command, CancellationToken cancellationToken)
        {
            await _colorRepository.DeleteAsync(command.Id);
            return Unit.Value;
        }
    }
}
