using AutoMapper;
using CarRegistry.Application.Interfaces;
using CarRegistry.Domain.Objects;
using MediatR;

namespace CarRegistry.Application.Features.Technicals.CarTypes.Commands
{
    public class CreateCarTypesCommandHandler : IRequestHandler<CreateCarTypesCommand>
    {
        private readonly IMapper _mapper;
        private readonly ICarTypeRepository _carTypeRepository;

        public CreateCarTypesCommandHandler(IMapper mapper, ICarTypeRepository carTypeRepository)
        {
            _carTypeRepository = carTypeRepository;
            _mapper = mapper;
        }

        public async Task<Unit> Handle(CreateCarTypesCommand command, CancellationToken cancellation) 
        {
            var carTypeToCreate = _mapper.Map<CarType>(command);
            carTypeToCreate.IsDeleted = false;
            carTypeToCreate.IsActive = true;
            await _carTypeRepository.AddAsync(carTypeToCreate);
            return Unit.Value;
        }
    }
}
