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
        

        public CreateOperationCommandHandler(IOperationRepository operationRepository,
        IPersonRepository personRepository)
        {
            _operationRepository = operationRepository;
            _personRepository = personRepository;
        }

        public async Task<int> Handle(CreateOperationCommand request, CancellationToken cancellationToken)
        { 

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
                ColorId = request.ColorId,
                CarTypeId = request.CarTypeId,
                FuelTypeId = (Domain.Enums.FuelTypes)request.FuelTypeId,
                SteeringWheelSideId = (Domain.Enums.Side)request.SteeringWheelSideId,
                MarkId = request.MarkId,
                ModelId = request.ModelId,
            };
            await _operationRepository.AddAsync(newOperation);

            return newOperation.Id;


        }
    }
}
