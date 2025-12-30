using CarRegistry.Application.Features.People.Commands;
using CarRegistry.Application.Interfaces;
using CarRegistry.Application.Validators.Shared;
using FluentValidation;

namespace CarRegistry.Application.Validators.People
{
    public class CreatePersonValidator : AbstractValidator<CreatePersonCommand>
    {
        private readonly IPersonRepository _personRepository;

        public CreatePersonValidator(IPersonRepository personRepository)
        {
            _personRepository = personRepository;

            RuleFor(x => x.name)
                .NotEmpty().WithMessage("Name field is empty")
                .MinimumLength(2).WithMessage("Name should contain at least 2 characters")
                .MaximumLength(20).WithMessage("Name cannot contain more than 20 characters")
                .Must(Constraints.LetterCheck).WithMessage("Invalid input");

            RuleFor(x => x.lastName)
                .NotEmpty().WithMessage("Last Name field is empty")
                .MinimumLength(2).WithMessage("Last Name should contain at least 2 characters")
                .MaximumLength(20).WithMessage("Last Name cannot contain more than 20 characters")
                .Must(Constraints.LetterCheck).WithMessage("Invalid input");

            RuleFor(x => x.personalNumber)
                .NotEmpty().WithMessage("Social Number field can't be empty")
                .Length(11).WithMessage("Social number must be 11 characters long")
                .MustAsync(IsUniqueSocialNumber).WithMessage("entry with that social number already exists")
                .Must(Constraints.BeNumeric).WithMessage("Social number should not contain non-numeric values");

            RuleFor(x => x.birthDate)
                .NotEmpty().WithMessage("date of birth should not be empty")
                .Must(Constraints.CheckAge).WithMessage("Should be adult");
        }

        private async Task<bool> IsUniqueSocialNumber(string socialNumber, CancellationToken cancellationToken) 
        {
            return await _personRepository.IsPersonUniqueAsync(socialNumber);
        }


    }
}
