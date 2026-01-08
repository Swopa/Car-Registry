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
        private readonly IColorRepository _colorRepository;
        private readonly ICarTypeRepository _carTypeRepository;
        private readonly IMarkRepository _markRepository;
        private readonly IModelRepository _modelRepository;
        public UpdateOperationValidator(IOperationRepository operationRepository, IPersonRepository personRepository, 
            IColorRepository colorRepository, ICarTypeRepository carTypeRepository, IMarkRepository markRepository, IModelRepository modelRepository)
        {
            _operationRepository = operationRepository;
            _personRepository = personRepository;
            _colorRepository = colorRepository;
            _carTypeRepository = carTypeRepository;
            _markRepository = markRepository;
            _modelRepository = modelRepository;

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

            When(command => command.UpdateDto.ColorId != null, () => 
            {
                RuleFor(x => x.UpdateDto.ColorId)
               .MustAsync(ColorExists).WithMessage("Provided color does not exist in database. please first insert the color.");
            });

            When(command => command.UpdateDto.CarTypeId != null, () =>
            {
                RuleFor(x => x.UpdateDto.CarTypeId)
                .MustAsync(CarTypeExists).WithMessage("Provided model does not exist in database. please first insert the model.");
            });

            When(command => command.UpdateDto.MarkId != null, () =>
            {
                RuleFor(x => x.UpdateDto.MarkId)
                .MustAsync(MarkExists).WithMessage("Provided mark does not exist in database. please first insert the mark.");
            });

            When(command => command.UpdateDto.ModelId != null, () =>
            {
                RuleFor(x => x.UpdateDto.ModelId)
                .MustAsync(ModelExists).WithMessage("Provided model does not exist in database. please first insert the model.");

                RuleFor(x => x.UpdateDto.ModelId)
                .MustAsync(async (command, modelId, cancellationToken) => await ModelMarkMatch(modelId, command.UpdateDto.MarkId, cancellationToken))
                 .WithMessage("The selected model does not belong to the selected mark.");
            });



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

        private async Task<bool> ColorExists(int? id, CancellationToken cancellationToken)
        {
            var color = await _colorRepository.GetByIdAsync(id.Value);
            if (color == null)
            {
                return false;
            }
            return true;
        }

        private async Task<bool> CarTypeExists(int? id, CancellationToken cancellationToken)
        {
            var carType = await _carTypeRepository.GetByIdAsync(id.Value);
            if (carType == null)
            {
                return false;
            }
            return true;
        }

        private async Task<bool> MarkExists(int? id, CancellationToken cancellationToken)
        {
            var mark = await _markRepository.GetByIdAsync(id.Value);
            if (mark == null)
            {
                return false;
            }
            return true;
        }

        private async Task<bool> ModelExists(int? id, CancellationToken cancellationToken)
        {
            var model = await _modelRepository.GetByIdAsync(id.Value);
            if (model == null)
            {
                return false;
            }
            return true;
        }

        private async Task<bool> ModelMarkMatch(int? modelId, int? markId, CancellationToken cancellationToken)
        {
            var model = await _modelRepository.GetByIdAsync(modelId.Value);
            if (model == null) return false;

            return model.MarkId == markId;
        }
    }
}
