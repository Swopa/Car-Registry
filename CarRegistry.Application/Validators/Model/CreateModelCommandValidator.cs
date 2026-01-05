using CarRegistry.Application.Features.Technicals.Models.Commands;
using CarRegistry.Application.Interfaces;
using FluentValidation;

namespace CarRegistry.Application.Validators.Model
{
    public class CreateModelCommandValidator : AbstractValidator<CreateModelCommand>
    {
        private readonly IModelRepository _modelRepository;

        public CreateModelCommandValidator(IModelRepository modelRepository)
        {
            _modelRepository = modelRepository;

            RuleFor(x => x.model).NotEmpty().WithMessage("Input is empty");
            RuleFor(x => x.mark).NotEmpty().WithMessage("Input is empty");

            RuleFor(command => command).MustAsync(DoesExist).WithMessage("Provided model already exists");
        }

        private async Task<bool> DoesExist(CreateModelCommand command, CancellationToken cancellationToken) 
        {
            return !(await _modelRepository.IsUnique(command.model, command.mark));
        }

    }
}
