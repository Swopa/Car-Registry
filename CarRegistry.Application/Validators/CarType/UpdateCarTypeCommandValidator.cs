using CarRegistry.Application.Features.Technicals.CarTypes.Commands;
using CarRegistry.Application.Interfaces;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Validators.CarType
{
    public class UpdateCarTypeCommandValidator : AbstractValidator<CreateCarTypesCommand>
    {
        private readonly ICarTypeRepository _carTypeRepository;

        public UpdateCarTypeCommandValidator(ICarTypeRepository carTypeRepository)
        {
            _carTypeRepository = carTypeRepository;

            When(command => command.Type != null, () =>
            {

                RuleFor(x => x.Type).NotEmpty().WithMessage("Can not be empty").MustAsync(DoesExist).WithMessage("Provided CarType already exists");
            });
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
