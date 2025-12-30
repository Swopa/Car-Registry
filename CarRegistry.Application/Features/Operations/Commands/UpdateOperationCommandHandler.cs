using CarRegistry.Application.Interfaces;
using CarRegistry.Domain.Enums;
using MediatR;
using System.Xml;

namespace CarRegistry.Application.Features.Operations.Commands
{
    public class UpdateOperationCommandHandler : IRequestHandler<UpdateOperationCommand>
    {
        private readonly IOperationRepository _operationRepository;
        private readonly IColorRepository _colorRepository;
        private readonly ICarTypeRepository _carTypeRepository;
        private readonly IPersonRepository _personRepository;
        private readonly ITechnicalRepository _technicalRepository;
        private readonly IFuelTypeRepository _fuelTypeRepository;
        private readonly IDrivingWheelSideRepository _drivingWheelSideRepository;
        private readonly IMarkRepository _markRepository;
        private readonly IModelRepository _modelRepository;

        public UpdateOperationCommandHandler(IOperationRepository operationRepository, 
            IColorRepository colorRepository, 
            ICarTypeRepository carTypeRepository,
            IPersonRepository personRepository,
            ITechnicalRepository technicalRepository,
            IFuelTypeRepository fuelTypeRepository,
            IDrivingWheelSideRepository drivingWheelSideRepository,
            IMarkRepository markRepository,
            IModelRepository modelRepository)
        {
            _carTypeRepository = carTypeRepository;
            _personRepository = personRepository;
            _colorRepository = colorRepository;
            _operationRepository = operationRepository;
            _technicalRepository = technicalRepository;
            _fuelTypeRepository = fuelTypeRepository;
            _drivingWheelSideRepository = drivingWheelSideRepository;
            _markRepository = markRepository;
            _modelRepository = modelRepository;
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

            if (dto.OperationTypeName is not null) 
            {
                if (Enum.TryParse<OperationTypes>(dto.OperationTypeName, ignoreCase: true, out var operationTypeEnum))
                {
                    operation.OperationTypeId = operationTypeEnum;
                }
                else
                {
                    throw new Exception("0");
                }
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

            if (dto.Color is not null) 
            { 
                var newColor = await _colorRepository.FindOrCreateByNameAsync(dto.Color);
                operation.ColorId = newColor.Id;
            }
            if (dto.CarType is not null) 
            {
                var newCarType = await _carTypeRepository.FindOrCreateByNameAsync(dto.CarType);
                operation.CarTypeId = newCarType.Id;
            }
            if (dto.FuelType is not null) 
            { 
                var fuelType = await _fuelTypeRepository.FindByNameAsync(dto.FuelType);

                if (fuelType == null) 
                {
                    throw new Exception("1");
                }

                operation.FuelTypeId = fuelType.Id;
            }
            if (dto.SteeringWheelSide is not null) 
            {
                var wheelSide = await _drivingWheelSideRepository.FindByNameAsync(dto.SteeringWheelSide);

                if (wheelSide == null) 
                {
                    throw new Exception("2");
                }
                operation.SteeringWheelSideId = wheelSide.Id;
            }


            if (dto.Mark is not null) 
            {
                var mark = await _markRepository.FindByNameAsync(dto.Mark);
                operation.MarkId = mark.Id;
            }
            
            if (dto.Model is not null) 
            { 
                var model = await _modelRepository.FindByNameAsync(dto.Model);
                operation.ModelId = model.Id;
            }

            await _operationRepository.UpdateAsync(operation);

            return Unit.Value;
        }
    
    }
}
