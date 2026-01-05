using CarRegistry.Application.Interfaces;
using MediatR;

namespace CarRegistry.Application.Features.Technicals.Models.Commands
{
    public class UpdateModelCommandHandler : IRequestHandler<UpdateModelCommand>
    {
        private readonly IModelRepository _modelRepository;
        private readonly IMarkRepository _markRepository;

        public UpdateModelCommandHandler(IModelRepository modelRepository, IMarkRepository markRepository)
        {
            _modelRepository = modelRepository;
            _markRepository = markRepository;
        }

        public async Task<Unit> Handle(UpdateModelCommand command, CancellationToken cancellationToken) 
        {
            var modelToUpdate = await _modelRepository.GetByIdAsync(command.Id);

            if (modelToUpdate is null)
            {
                throw new Exception($"Model with id {command.Id} was not found.");
            }

            if (command.model != null)
            {
                modelToUpdate.Name = command.model;
            }

            if (command.mark != null) 
            {
                var newMark = await _markRepository.FindByNameAsync(command.mark);

                if (newMark is null) 
                {
                    throw new Exception($"The specified mark '{command.mark}' does not exist.");
                }

                modelToUpdate.MarkId = newMark.Id;
            }

            await _modelRepository.UpdateModelAsync(modelToUpdate);
            return Unit.Value;
        }
    }
}
