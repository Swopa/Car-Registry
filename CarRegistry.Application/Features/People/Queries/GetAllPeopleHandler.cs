using AutoMapper;
using CarRegistry.Application.Dtos;
using CarRegistry.Application.Interfaces;
using MediatR;

namespace CarRegistry.Application.Features.People.Queries
{
    public class GetAllPeopleHandler : IRequestHandler<GetAllPeopleQuery, List<PersonDto>>
    {
        private readonly IMapper _mapper;
        private readonly IPersonRepository _repository;

        public GetAllPeopleHandler(IMapper mapper, IPersonRepository repository)
        {
            _mapper = mapper;
            _repository = repository;
        }

        public async Task<List<PersonDto>> Handle(GetAllPeopleQuery query, CancellationToken cancellation)
        {
            var peopleFromDb = await _repository.GetAllAsync(query.id, query.name, query.lastName, query.personalNumber, query.pageNumber, query.pageSize);
            var PersonDtos = _mapper.Map<List<PersonDto>>(peopleFromDb.ToList());
            return PersonDtos;
        }
    }
}
