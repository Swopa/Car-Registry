using AutoMapper;
using CarRegistry.Application.Dtos;
using CarRegistry.Application.Features.Technicals.Marks.Queries;
using CarRegistry.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Features.Technicals.Models.Queries
{
    public class GetAllModelsQueryHandler : IRequestHandler<GetAllModelsQuery, List<ModelDto>>
    {
        private readonly IModelRepository _modelRepository;
        private readonly IMapper _mapper;

        public GetAllModelsQueryHandler(IModelRepository modelRepository, IMapper mapper)
        {
            _mapper = mapper;
            _modelRepository = modelRepository;
        }

        public async Task<List<ModelDto>> Handle(GetAllModelsQuery query, CancellationToken cancellation)
        {
            var modelsFromDb = await _modelRepository.GetAllAsync();
            var modelDtos = _mapper.Map<List<ModelDto>>(modelsFromDb.ToList());
            return modelDtos;
        }
    }
}
