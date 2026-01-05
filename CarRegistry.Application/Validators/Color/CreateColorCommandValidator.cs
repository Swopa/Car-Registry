using CarRegistry.Application.Features.Technicals.Colors.Commands;
using CarRegistry.Application.Interfaces;
using FluentValidation;

namespace CarRegistry.Application.Validators.Color
{
    public class CreateColorCommandValidator : AbstractValidator<CreateColorCommand>
    {
        private readonly IColorRepository _colorRepository;

        public CreateColorCommandValidator(IColorRepository colorRepository)
        {
            _colorRepository = colorRepository;

            RuleFor(x => x.Type).NotEmpty().WithMessage("Can not be empty").MustAsync(DoesExist).WithMessage("Provided Color already exists");
        }


        private async Task<bool> DoesExist(string name, CancellationToken cancellationToken) 
        { 
            var color = await _colorRepository.FindByNameAsync(name);
            if (color == null) 
            {
                return true;
            }
            return false;
        }
    }
}
