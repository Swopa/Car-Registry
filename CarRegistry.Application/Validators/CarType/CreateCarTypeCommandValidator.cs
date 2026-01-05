using CarRegistry.Application.Features.Technicals.CarTypes.Commands;
using CarRegistry.Application.Interfaces;
using FluentValidation;

namespace CarRegistry.Application.Validators.CarType
{
    public class CreateCarTypeCommandValidator : AbstractValidator<CreateCarTypesCommand>
    {
        private readonly ICarTypeRepository _carTypeRepository;

        public CreateCarTypeCommandValidator(ICarTypeRepository carTypeRepository)
        {
            _carTypeRepository = carTypeRepository;

            RuleFor(x => x.Type).NotEmpty().WithMessage("Can not be empty").MustAsync(DoesExist).WithMessage("Provided CarType already exists");
        }

        private async Task<bool> DoesExist(string name, CancellationToken cancellationToken)
        {
            var carType = await _carTypeRepository.FindByNameAsync(name);
            if (carType == null)
            {
                return true;
            }
            return false;
        }
    }
}
