using CarRegistry.Application.Features.Technicals.Models.Commands;
using CarRegistry.Application.Interfaces;
using FluentValidation;

namespace CarRegistry.Application.Validators.Model
{
    public class UpdateModelCommandValidator : AbstractValidator<UpdateModelCommand>
    {
        private readonly IModelRepository _modelRepository;
        private readonly IMarkRepository _markRepository;

        public UpdateModelCommandValidator(IModelRepository modelRepository, IMarkRepository markRepository)
        {
            _modelRepository = modelRepository;
            _markRepository = markRepository;

            When(command => command.mark != null, () =>
            {

                RuleFor(x => x.mark).MustAsync(DoesExist).WithMessage("Provided mark does not exist. please first insert the mark and update after.");
            });
        }

        private async Task<bool> DoesExist(string name, CancellationToken cancellationToken)
        {
            var mark = await _markRepository.FindByNameAsync(name);
            if (mark is null)
            {
                return false;
            }
            return true;
        }
    }
}
