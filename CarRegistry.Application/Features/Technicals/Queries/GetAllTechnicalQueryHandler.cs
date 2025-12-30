using AutoMapper;
using CarRegistry.Application.Dtos;
using CarRegistry.Application.Interfaces;
using MediatR;

namespace CarRegistry.Application.Features.Technicals.Queries
{
    public class GetAllTechnicalQueryHandler : IRequestHandler<GetAllTechnicalQuery, List<TechnicalDto>>
    {
        private readonly IMapper _mapper;
        private readonly ITechnicalRepository _repository;
        public GetAllTechnicalQueryHandler(IMapper mapper, ITechnicalRepository repository)
        {
            _mapper = mapper;
            _repository = repository;
        }

        public async Task<List<TechnicalDto>> Handle(GetAllTechnicalQuery query, CancellationToken cancellation) 
        {
            var technicalsFromDb = await _repository.GetAllAsync(query.id, query.color, query.drivingWheelSide, query.fuelType, query.carType);
            var technicalDtos = _mapper.Map<List<TechnicalDto>>(technicalsFromDb.ToList());
            return technicalDtos;
        }
    }
}
