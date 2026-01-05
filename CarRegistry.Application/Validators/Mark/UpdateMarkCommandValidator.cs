using CarRegistry.Application.Features.Technicals.Marks.Commands;
using CarRegistry.Application.Interfaces;
using FluentValidation;

namespace CarRegistry.Application.Validators.Mark
{
    public class UpdateMarkCommandValidator : AbstractValidator<UpdateMarkCommand>
    {
        private readonly IMarkRepository _markRepository;

        public UpdateMarkCommandValidator(IMarkRepository markRepository)
        {
            _markRepository = markRepository;

            When(command => command.Name != null, () =>
            {

                RuleFor(x => x.Name).NotEmpty().WithMessage("Can not be empty").MustAsync(DoesExist).WithMessage("Provided CarType already exists");
            });
        }

        private async Task<bool> DoesExist(string name, CancellationToken cancellationToken)
        {
            var mark = await _markRepository.FindByNameAsync(name);
            if (mark is null)
            {
                return true;
            }
            return false;
        }


    }
}
