using CarRegistry.Application.Features.Technicals.Marks.Commands;
using CarRegistry.Application.Interfaces;
using FluentValidation;

namespace CarRegistry.Application.Validators.Mark
{
    public class CreateMarkCommandValidator : AbstractValidator<CreateMarkCommand>
    {
        IMarkRepository _markRepository;

        public CreateMarkCommandValidator(IMarkRepository markRepository)
        {
            _markRepository = markRepository;

            RuleFor(x => x.name).NotEmpty().WithMessage("Provide input").MustAsync(DoesExist).WithMessage("Mark already exists in database");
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
