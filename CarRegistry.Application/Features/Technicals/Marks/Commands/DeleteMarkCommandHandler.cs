using CarRegistry.Application.Features.Operations.Commands;
using CarRegistry.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Features.Technicals.Marks.Commands
{
    public class DeleteMarkCommandHandler : IRequestHandler<DeleteMarkCommand>
    {
        private readonly IMarkRepository _markRepository;

        public DeleteMarkCommandHandler(IMarkRepository markRepository)
        {
            _markRepository = markRepository;
        }

        public async Task<Unit> Handle(DeleteMarkCommand command, CancellationToken cancellationToken)
        {
            await _markRepository.DeleteAsync(command.Id);
            return Unit.Value;
        }
    }
}
