using CarRegistry.Application.Interfaces;
using CarRegistry.Domain.Enums;
using MediatR;
using System.Xml;

namespace CarRegistry.Application.Features.Operations.Commands
{
    public class UpdateOperationCommandHandler : IRequestHandler<UpdateOperationCommand>
    {
        private readonly IOperationRepository _operationRepository;
       

        public UpdateOperationCommandHandler(IOperationRepository operationRepository)
        {
            _operationRepository = operationRepository;
        }


        public async Task<Unit> Handle(UpdateOperationCommand request, CancellationToken cancellation)
        {
            var operation = await _operationRepository.GetFullOperationByIdAsync(request.OperationId);

            if (operation == null)
            {
                throw new Exception("Not Found");
            }

            var dto = request.UpdateDto;

            if (dto.VinCode is not null)
            {
                operation.VinCode = dto.VinCode;
            }
            if (dto.ReleaseYear.HasValue)
            {
                operation.ReleaseYear = dto.ReleaseYear.Value;
            }

            if (dto.OperationTypeId.HasValue && dto.OperationTypeId != 0) 
            {
                operation.OperationTypeId = (OperationTypes)dto.OperationTypeId.Value;
                
            }

            if (dto.PersonName is not null) 
            { 
                operation.Person.Name = dto.PersonName;
            }
            if (dto.PersonLastName is not null) 
            { 
                operation.Person.LastName = dto.PersonLastName;
            }
            if (dto.PersonalNumber is not null) 
            { 
                operation.Person.PersonalNumber = dto.PersonalNumber;
            }

            if (dto.ColorId.HasValue) 
            { 
                operation.ColorId = dto.ColorId.Value;
            }
            if (dto.CarTypeId.HasValue) 
            {
                operation.CarTypeId = dto.CarTypeId.Value;
            }
            if (dto.FuelTypeId.HasValue) 
            { 
                operation.FuelTypeId = (FuelTypes)dto.FuelTypeId.Value;
            }
            if (dto.SteeringWheelSideId.HasValue) 
            {
                operation.SteeringWheelSideId = (Side)dto.SteeringWheelSideId.Value;
            }


            if (dto.MarkId.HasValue) 
            {
                operation.MarkId = dto.MarkId.Value;
            }
            
            if (dto.ModelId.HasValue) 
            { 
                operation.ModelId = dto.ModelId.Value;
            }

            await _operationRepository.UpdateAsync(operation);

            return Unit.Value;
        }
    
    }
}
