using AutoMapper;
using CarRegistry.Application.Dtos;
using CarRegistry.Application.Interfaces;
using MediatR;

namespace CarRegistry.Application.Features.Operations.Queries
{
    public class GetAllOperationsHandler : IRequestHandler<GetAllOperations, List<OperationGetDto>>
    {
        private readonly IMapper _mapper;
        private readonly IOperationRepository _repository;

        public GetAllOperationsHandler(IMapper mapper, IOperationRepository repository)
        {
            _mapper = mapper;
            _repository = repository;
        }

        public async Task<List<OperationGetDto>> Handle(GetAllOperations query, CancellationToken cancellation) 
        {
            var OperationsFromDb = await _repository.GetAllAsync(query.vinCode, query.operationType, query.creationDate, query.releaseYear,
                query.personId, query.personalNumber, query.personName, query.personLastName, query.mark, query.model, query.colorName, query.carType, query.fuelType, query.steeringWheelSide, query.PageNumber, query.PageSize);

            var operationDtos = _mapper.Map<List<OperationGetDto>>(OperationsFromDb);
            return operationDtos;
        }
    }
}
