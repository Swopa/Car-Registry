using CarRegistry.Application.Features.Technicals.Colors.Commands;
using CarRegistry.Application.Interfaces;
using FluentValidation;

namespace CarRegistry.Application.Validators.Color
{
    public class UpdateColorCommandValidator : AbstractValidator<UpdateColorCommand>
    {
        private readonly IColorRepository _colorRepository;

        public UpdateColorCommandValidator(IColorRepository colorRepository)
        {
            _colorRepository = colorRepository;

            When(command => command.Type != null, () =>
            {

                RuleFor(x => x.Type).NotEmpty().WithMessage("Can not be empty").MustAsync(DoesExist).WithMessage("Provided Color already exists");
            });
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
