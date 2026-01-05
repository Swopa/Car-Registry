using CarRegistry.Application.Features.Technicals.Colors.Commands;
using CarRegistry.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Features.Technicals.CarTypes.Commands
{
    public class UpdateCarTypeCommandHandler : IRequestHandler<UpdateCarTypeCommand>
    {
        private readonly ICarTypeRepository _carTypeRepository;

        public UpdateCarTypeCommandHandler(ICarTypeRepository carTypeRepository)
        {
            _carTypeRepository = carTypeRepository;
        }

        public async Task<Unit> Handle(UpdateCarTypeCommand command, CancellationToken cancellationToken) 
        {
            var carTypeToUpdate = await _carTypeRepository.GetByIdAsync(command.Id);
            if (carTypeToUpdate is null) 
            {
                throw new Exception($"Color with id {command.Id} was not found.");
            }

            if (command.CarType != null) 
            { 
                carTypeToUpdate.Type = command.CarType;
            }

            await _carTypeRepository.UpdateCarTypeAsync(carTypeToUpdate);
            return Unit.Value;
        }
    }
}
