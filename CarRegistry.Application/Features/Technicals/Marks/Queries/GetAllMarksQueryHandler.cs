using AutoMapper;
using CarRegistry.Application.Dtos;
using CarRegistry.Application.Features.Technicals.Colors.Queries;
using CarRegistry.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Features.Technicals.Marks.Queries
{
    public class GetAllMarksQueryHandler : IRequestHandler<GetAllMarksQuery, List<MarkDto>>
    {
        private readonly IMarkRepository _markRepository;
        private readonly IMapper _mapper;

        public GetAllMarksQueryHandler(IMarkRepository markRepository, IMapper mapper)
        {
            _markRepository = markRepository;
            _mapper = mapper;
        }

        public async Task<List<MarkDto>> Handle(GetAllMarksQuery query, CancellationToken cancellation)
        {
            var marksFromDb = await _markRepository.GetAllAsync();
            var markDtos = _mapper.Map<List<MarkDto>>(marksFromDb.ToList());
            return markDtos;
        }
    }
}
