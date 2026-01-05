using CarRegistry.Application.Features.Operations.Commands;
using CarRegistry.Application.Interfaces;
using CarRegistry.Application.Validators.Shared;
using FluentValidation;

namespace CarRegistry.Application.Validators.Operations
{
    public class CreateOperationValidator : AbstractValidator<CreateOperationCommand>
    {
        private readonly IOperationRepository _operationRepository;
        private readonly IPersonRepository _personRepository;
        public CreateOperationValidator(IOperationRepository operationRepository, IPersonRepository personRepository)
        {

            _operationRepository = operationRepository;
            _personRepository = personRepository;


            RuleFor(command => command)
                .MustAsync(BeUniqueOperation)
                .WithMessage("This person already has this type of document for this VIN code.");

            RuleFor(x => x.VinCode)
                .NotEmpty().WithMessage("Valid Vincode Should be proided")
                .Length(17).WithMessage("Vin code should be 17 characters long");

            RuleFor(x => x.OperationTypeId);

            RuleFor(x => x.ReleaseYear)
                .NotEmpty().WithMessage("Release year is required")
                .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow)).WithMessage("Release year cannot be in the future");

            RuleFor(x => x.PersonName)
                .NotEmpty().WithMessage("Name field is empty")
                .MinimumLength(2).WithMessage("Name should contain at least 2 characters")
                .MaximumLength(20).WithMessage("Name cannot contain more than 20 characters")
                .Must(Constraints.LetterCheck).WithMessage("Invalid input");

            RuleFor(x => x.PersonLastName)
                .NotEmpty().WithMessage("Last Name field is empty")
                .MinimumLength(2).WithMessage("Last Name should contain at least 2 characters")
                .MaximumLength(20).WithMessage("Last Name cannot contain more than 20 characters")
                .Must(Constraints.LetterCheck).WithMessage("Invalid input");

            RuleFor(x => x.PersonalNumber)
                .NotEmpty().WithMessage("Social Number field can't be empty")
                .Length(11).WithMessage("Social number must be 11 characters long")
                .Must(Constraints.BeNumeric).WithMessage("Social number should not contain non-numeric values");

            RuleFor(x => x.BirthDate)
                .NotEmpty().WithMessage("date of birth should be provided")
                .Must(Constraints.CheckAge).WithMessage("Should be adult");

            RuleFor(x => x.ColorName)
                .NotEmpty().WithMessage("Color should be provided");

            RuleFor(x => x.CarTypeName)
                .NotEmpty().WithMessage("Car type should be provided");

            RuleFor(x => x.FuelTypeName)
                .NotEmpty().WithMessage("Fuel type should be provided");

            RuleFor(x => x.Mark)
                .NotEmpty().WithMessage("Fuel type should be provided");

            RuleFor(x => x.Model)
                .NotEmpty().WithMessage("Fuel type should be provided");

            RuleFor(x => x.SteeringWheelSideName);
        }

        private async Task<bool> BeUniqueOperation(CreateOperationCommand command, CancellationToken cancellationToken)
        {
            var person = await _personRepository.FindByPersonalNumberAsync(command.PersonalNumber);

            if (person == null)
            {
                return true;
            }

            var operationExists = await _operationRepository.DoesOperationExistAsync(
                command.VinCode,
                person.Id,
                command.OperationTypeId
            );

            
            return !operationExists;
        }
    }
}
