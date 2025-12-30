using CarRegistry.Application.Features.People.Commands;
using CarRegistry.Application.Interfaces;
using CarRegistry.Application.Validators.Shared;
using FluentValidation;

namespace CarRegistry.Application.Validators.People
{
    public class UpdatePersonValidator : AbstractValidator<UpdatePersonCommand>
    {
        private readonly IPersonRepository _personRepository;
        public UpdatePersonValidator(IPersonRepository personRepository)
        {
            _personRepository = personRepository;

            When(command => command.name != null, () => {
                RuleFor(x => x.name)
                .MinimumLength(2).WithMessage("Name should contain at least 2 characters")
                .MaximumLength(20).WithMessage("Name cannot contain more than 20 characters")
                .Must(Constraints.LetterCheck).WithMessage("Input only georgian or english letters");
            });

            When(command => command.lastName != null, () => {
                RuleFor(x => x.lastName)
                .MinimumLength(2).WithMessage("Last Name should contain at least 2 characters")
                .MaximumLength(20).WithMessage("Last Name cannot contain more than 20 characters")
                .Must(Constraints.LetterCheck).WithMessage("Input only georgian or english letters");
            });

            When(command => command.personalNumber != null, () => {
                RuleFor(x => x.personalNumber)
                .Length(11).WithMessage("Social number must be 11 characters long")
                .MustAsync(IsUniqueSocialNumber).WithMessage("entry with that social number already exists")
                .Must(Constraints.BeNumeric).WithMessage("Social number should not contain non-numeric values");
            });

            When(command => command.birthDate != null, () => 
            {

                RuleFor(x => x.birthDate)
                    .Must(Constraints.CheckAge).WithMessage("Should be adult");
            });
        }

        private async Task<bool> IsUniqueSocialNumber(string socialNumber, CancellationToken cancellationToken)
        {
            return await _personRepository.IsPersonUniqueAsync(socialNumber);
        }
    }
}
