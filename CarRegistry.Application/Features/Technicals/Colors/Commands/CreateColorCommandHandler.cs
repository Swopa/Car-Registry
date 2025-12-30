using AutoMapper;
using CarRegistry.Application.Interfaces;
using CarRegistry.Domain.Objects;
using MediatR;

namespace CarRegistry.Application.Features.Technicals.Colors.Commands
{
    public class CreateColorCommandHandler : IRequestHandler<CreateColorCommand>
    {
        private readonly IMapper _mapper;
        private readonly IColorRepository _colorRepository;

        public CreateColorCommandHandler(IMapper mapper, IColorRepository colorRepository)
        {
            _colorRepository = colorRepository;
            _mapper = mapper;
        }

        public async Task<Unit> Handle(CreateColorCommand command, CancellationToken cancellation) 
        {
            var ColorToCreate = _mapper.Map<Color>(command);
            ColorToCreate.IsActive = true;
            ColorToCreate.IsDeleted = false;
            await _colorRepository.AddAsync(ColorToCreate);
            return Unit.Value;
        }
    }
}
