using CarRegistry.Application.Features.Operations.Commands;
using CarRegistry.Application.Interfaces;
using CarRegistry.Application.Validators.Shared;
using FluentValidation;

namespace CarRegistry.Application.Validators.Operations
{
    public class UpdateOperationValidator : AbstractValidator<UpdateOperationCommand>
    {
        private readonly IOperationRepository _operationRepository;
        private readonly IPersonRepository _personRepository;

        public UpdateOperationValidator(IOperationRepository operationRepository, IPersonRepository personRepository)
        {
            _operationRepository = operationRepository;
            _personRepository = personRepository;

            When(command => command.UpdateDto.VinCode != null, () => 
            {
                RuleFor(x => x.UpdateDto.VinCode)
                .Length(17).WithMessage("Vin code should be 17 characters long");
            });

            When(command => command.UpdateDto.ReleaseYear != null, () =>
            {
                RuleFor(x => x.UpdateDto.ReleaseYear)
                .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow)).WithMessage("Release year cannot be in the future");

            });

            When(command => command.UpdateDto.PersonName != null, () =>
            {
                RuleFor(x => x.UpdateDto.PersonName)
                .MinimumLength(2).WithMessage("Name should contain at least 2 characters")
                .MaximumLength(20).WithMessage("Name cannot contain more than 20 characters")
                .Must(Constraints.LetterCheck).WithMessage("Invalid input");
            });

            When(command => command.UpdateDto.PersonLastName != null, () =>
            {
                RuleFor(x => x.UpdateDto.PersonLastName)
                .MinimumLength(2).WithMessage("Last Name should contain at least 2 characters")
                .MaximumLength(20).WithMessage("Last Name cannot contain more than 20 characters")
                .Must(Constraints.LetterCheck).WithMessage("Invalid input");
            });
        }
    }
}
