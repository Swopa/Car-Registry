using CarRegistry.Application.Features.Operations.Commands;
using CarRegistry.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Features.Technicals.CarTypes.Commands
{
    public class DeleteCarTypeCommandHandler : IRequestHandler<DeleteCarTypeCommand>
    {
        private readonly ICarTypeRepository _carTypeRepository;

        public DeleteCarTypeCommandHandler(ICarTypeRepository carTypeRepository)
        {
            _carTypeRepository = carTypeRepository;
        }

        public async Task<Unit> Handle(DeleteCarTypeCommand command, CancellationToken cancellationToken)
        {
            await _carTypeRepository.DeleteAsync(command.Id);
            return Unit.Value;
        }
    }
}
