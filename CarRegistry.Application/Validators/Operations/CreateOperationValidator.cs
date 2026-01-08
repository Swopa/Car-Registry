using CarRegistry.Application.Features.Operations.Commands;
using CarRegistry.Application.Interfaces;
using CarRegistry.Application.Validators.Shared;
using FluentValidation;
using System.Xml.Linq;

namespace CarRegistry.Application.Validators.Operations
{
    public class CreateOperationValidator : AbstractValidator<CreateOperationCommand>
    {
        private readonly IOperationRepository _operationRepository;
        private readonly IPersonRepository _personRepository;
        private readonly IColorRepository _colorRepository;
        private readonly ICarTypeRepository _carTypeRepository;
        private readonly IMarkRepository _markRepository;
        private readonly IModelRepository _modelRepository;
        public CreateOperationValidator(IOperationRepository operationRepository, IPersonRepository personRepository, 
            IColorRepository colorRepository, ICarTypeRepository carTypeRepository, IMarkRepository markRepository, IModelRepository modelRepository)
        {

            _operationRepository = operationRepository;
            _personRepository = personRepository;
            _colorRepository = colorRepository;
            _carTypeRepository = carTypeRepository;
            _markRepository = markRepository;
            _modelRepository = modelRepository;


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

            RuleFor(x => x.ColorId)
                .NotEmpty().WithMessage("Provide Color")
                .MustAsync(ColorExists).WithMessage("Provided color does not exist in database. please first insert the color.");

            RuleFor(x => x.CarTypeId)
                .NotEmpty().WithMessage("Provide CarType")
                .MustAsync(CarTypeExists).WithMessage("Provided car type does not exist in database. please first insert the car type.");

            RuleFor(x => x.MarkId)
                .NotEmpty().WithMessage("Provide Mark")
                .MustAsync(MarkExists).WithMessage("Provided mark does not exist in database. please first insert the mark.");

            RuleFor(x => x.ModelId)
                .NotEmpty().WithMessage("Provide Model")
                .MustAsync(ModelExists).WithMessage("Provided model does not exist in database. please first insert the model.");

            RuleFor(x => x.ModelId)
                .MustAsync(async (command, modelId, cancellationToken) => await ModelMarkMatch(modelId, command.MarkId, cancellationToken))
                 .WithMessage("The selected model does not belong to the selected mark.");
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

        private async Task<bool> ColorExists(int id, CancellationToken cancellationToken) 
        {
            var color = await _colorRepository.GetByIdAsync(id);
            if (color == null)
            {
                return false;
            }
            return true;
        }

        private async Task<bool> CarTypeExists(int id, CancellationToken cancellationToken)
        {
            var carType = await _carTypeRepository.GetByIdAsync(id);
            if (carType == null)
            {
                return false;
            }
            return true;
        }

        private async Task<bool> MarkExists(int id, CancellationToken cancellationToken)
        {
            var mark = await _markRepository.GetByIdAsync(id);
            if (mark == null)
            {
                return false;
            }
            return true;
        }

        private async Task<bool> ModelExists(int id, CancellationToken cancellationToken)
        {
            var model = await _modelRepository.GetByIdAsync(id);
            if (model == null)
            {
                return false;
            }
            return true;
        }

        private async Task<bool> ModelMarkMatch(int modelId, int markId, CancellationToken cancellationToken)
        {
            var model = await _modelRepository.GetByIdAsync(modelId);
            if (model == null) return false; 

            return model.MarkId == markId;
        }
    }
}
