using AutoMapper;
using CarRegistry.Application.Dtos;
using CarRegistry.Application.Features.People.Queries;
using CarRegistry.Application.Interfaces;
using CarRegistry.Domain.Objects;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Features.Technicals.Colors.Queries
{
    public class GetAllColorsQueryHandler : IRequestHandler<GetAllColorsQuery ,List<ColorDto>>
    {
        private readonly IColorRepository _colorRepository;
        private readonly IMapper _mapper;

        public GetAllColorsQueryHandler(IColorRepository colorRepository, IMapper mapper)
        {
            _colorRepository = colorRepository;
            _mapper = mapper;
        }

        public async Task<List<ColorDto>> Handle(GetAllColorsQuery query, CancellationToken cancellation)
        {
            var colorsFromDb = await _colorRepository.GetAllAsync();
            var colorDtos = _mapper.Map<List<ColorDto>>(colorsFromDb.ToList());
            return colorDtos;
        }
    }
}
