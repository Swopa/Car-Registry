using AutoMapper;
using CarRegistry.Application.Interfaces;
using MediatR;

namespace CarRegistry.Application.Features.Technicals.Colors.Commands
{
    public class UpdateColorCommandHandler : IRequestHandler<UpdateColorCommand>
    {
        private readonly IMapper _mapper;
        private readonly IColorRepository _colorRepository;

        public UpdateColorCommandHandler(IMapper mapper, IColorRepository colorRepository)
        {
            _colorRepository = colorRepository;
            _mapper = mapper;
        }

        public async Task<Unit> Handle(UpdateColorCommand updateColorCommand, CancellationToken cancellationToken) 
        {
            var colorToUpdate = await _colorRepository.GetByIdAsync(updateColorCommand.Id);

            if (colorToUpdate is null)
            {
                throw new Exception($"Color with id {updateColorCommand.Id} was not found.");
            }

            if (updateColorCommand.Type != null)
            {
                colorToUpdate.Type = updateColorCommand.Type;
            }

            await _colorRepository.UpdateColorAsync(colorToUpdate);
            return Unit.Value;
        }
    }
}
