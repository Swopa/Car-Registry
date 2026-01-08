using AutoMapper;
using CarRegistry.Application.Dtos;
using CarRegistry.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Features.Operations.Queries
{
    public class GetOperationByIdQueryHandler : IRequestHandler<GetOperationByIdQuery, OperationDto>
    {
        private readonly IOperationRepository _operationRepository;
        private readonly IMapper _mapper;

        public GetOperationByIdQueryHandler(IOperationRepository operationRepository, IMapper mapper)
        {
            _mapper = mapper;
            _operationRepository = operationRepository;
        }

        public async Task<OperationDto> Handle(GetOperationByIdQuery query, CancellationToken cancellationToken) 
        {
            var operation = await _operationRepository.GetByIdAsync(query.Id);
            var operationDto = _mapper.Map<OperationDto>(operation);
            return operationDto;
        }
    }
}
