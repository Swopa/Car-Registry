using AutoMapper;
using CarRegistry.Application.Dtos;
using CarRegistry.Application.Interfaces;
using CarRegistry.Domain.Objects;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Features.Technicals.CarTypes.Queries
{
    public class GetAllCarTypesQueryHandler : IRequestHandler<GetAllCarTypesQuery, List<CarTypesDto>>
    {
        private readonly ICarTypeRepository _carTypeRepository;
        private readonly IMapper _mapper;

        public GetAllCarTypesQueryHandler(ICarTypeRepository carTypeRepository, IMapper mapper)
        {
            _carTypeRepository = carTypeRepository;
            _mapper = mapper;
        }

        public async Task<List<CarTypesDto>> Handle(GetAllCarTypesQuery request, CancellationToken cancellationToken) 
        {
            var carTypes = await _carTypeRepository.GetAllAsync();
            var dtos = _mapper.Map<List<CarTypesDto>>(carTypes);
            return dtos;
        }
    }
}
