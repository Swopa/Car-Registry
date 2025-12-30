using CarRegistry.Application.Interfaces;
using CarRegistry.Domain.Objects;
using FluentValidation;
using MediatR;

namespace CarRegistry.Application.Features.Operations.Commands
{
    public class CreateOperationCommandHandler : IRequestHandler<CreateOperationCommand, int>
    {
        private readonly IOperationRepository _operationRepository;
        private readonly IPersonRepository _personRepository;
        private readonly ITechnicalRepository _technicalRepository;
        private readonly IColorRepository _colorRepository;
        private readonly ICarTypeRepository _carTypeRepository;
        private readonly IFuelTypeRepository _fuelTypeRepository;
        private readonly IDrivingWheelSideRepository _drivingWheelSideRepository;
        private readonly IModelRepository _modelRepository;
        private readonly IMarkRepository _markRepository;

        public CreateOperationCommandHandler(IOperationRepository operationRepository,
        IPersonRepository personRepository,
        ITechnicalRepository technicalRepository,
        IColorRepository colorRepository,
        ICarTypeRepository carTypeRepository,
        IFuelTypeRepository fuelTypeRepository,
        IDrivingWheelSideRepository drivingWheelSideRepository,
        IModelRepository modelRepository,
        IMarkRepository markRepository)
        {
            _operationRepository = operationRepository;
            _personRepository = personRepository;
            _technicalRepository = technicalRepository;
            _colorRepository = colorRepository;
            _carTypeRepository = carTypeRepository;
            _fuelTypeRepository = fuelTypeRepository;
            _drivingWheelSideRepository = drivingWheelSideRepository;
            _modelRepository = modelRepository;
            _markRepository = markRepository;
        }

        public async Task<int> Handle(CreateOperationCommand request, CancellationToken cancellationToken)
        { 
            var color = await _colorRepository.FindByNameAsync(request.ColorName);
            if (color == null)
            {
                color = new Color { Type = request.ColorName, IsActive = true };
                await _colorRepository.AddAsync(color);
            }
            var carType = await _carTypeRepository.FindByNameAsync(request.CarTypeName);
            if (carType == null)
            {
                carType = new CarType { Type = request.CarTypeName, IsActive = true };
                await _carTypeRepository.AddAsync(carType);
            }

            var fuelType = await _fuelTypeRepository.FindByNameAsync(request.FuelTypeName);
            if (fuelType == null)
                throw new ValidationException($"Invalid fuel type provided: '{request.FuelTypeName}'");

            var wheelSide = await _drivingWheelSideRepository.FindByNameAsync(request.SteeringWheelSideName);
            if (wheelSide == null)
                throw new ValidationException($"Invalid steering wheel side provided: '{request.SteeringWheelSideName}'");

            
            var mark = await _markRepository.FindByNameAsync(request.Mark);
            if (mark == null)
            {
                mark = new Mark { Name = request.Mark, IsActive = true };
                await _markRepository.AddAsync(mark);
            }
            

            var model = await _modelRepository.FindByNameAsync(request.Model);
            if (model == null)
            {
                model = new Model { Name = request.Model, Mark = mark, IsActive = true };
                await _modelRepository.AddAsync(model);
            }
            



            var person = await _personRepository.FindByPersonalNumberAsync(request.PersonalNumber);


            if (person != null)
            {
                bool nameMatches = person.Name.Equals(request.PersonName, StringComparison.OrdinalIgnoreCase);
                bool lastNameMatches = person.LastName.Equals(request.PersonLastName, StringComparison.OrdinalIgnoreCase);

                if (!nameMatches || !lastNameMatches)
                {
                    throw new ValidationException($"A person with personal number '{request.PersonalNumber}' already exists but with a different name ('{person.Name} {person.LastName}'). Please correct the data and try again.");
                }
            }
            else
            {
                person = new Person
                {
                    Name = request.PersonName,
                    LastName = request.PersonLastName,
                    PersonalNumber = request.PersonalNumber,
                    BirthDate = request.BirthDate,
                    IsActive = true
                };
                await _personRepository.AddAsync(person);
            }
            

            

            var newOperation = new Operation
            {
                VinCode = request.VinCode,
                ReleaseYear = request.ReleaseYear,
                OperationTypeId = request.OperationTypeId,
                CreationYear = DateTime.UtcNow,
                IsActive = true,
                PersonId = person.Id, 
                ColorId = color.Id,
                CarTypeId = carType.Id,
                FuelTypeId = fuelType.Id,
                SteeringWheelSideId = wheelSide.Id,
                MarkId = mark.Id,
                ModelId = model.Id,
            };
            await _operationRepository.AddAsync(newOperation);

            return newOperation.Id;


        }
    }
}
