using CarRegistry.Application.Features.Technicals.Colors.Commands;
using CarRegistry.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Features.Technicals.Marks.Commands
{
    public class UpdateMarkCommandHandler : IRequestHandler<UpdateMarkCommand>
    {
        private readonly IMarkRepository _markRepository;

        public UpdateMarkCommandHandler(IMarkRepository markRepository)
        {
            _markRepository = markRepository;
        }

        public async Task<Unit> Handle(UpdateMarkCommand command, CancellationToken cancellationToken) 
        {
            var markToUpdate = await _markRepository.GetByIdAsync(command.Id);

            if (markToUpdate is null)
            {
                throw new Exception($"Color with id {command.Id} was not found.");
            }

            if (command.Name != null)
            {
                markToUpdate.Name = command.Name;
            }

            await _markRepository.UpdateMarkAsync(markToUpdate);
            return Unit.Value;
        }
    }
}
