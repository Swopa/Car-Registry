using AutoMapper;
using CarRegistry.Application.Dtos;
using CarRegistry.Application.Features.Operations.Queries;
using CarRegistry.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Features.People.Queries
{
    public class GetPersonByIdQueryHandler : IRequestHandler<GetPersonByIdQuery, PersonDto>
    {
        private readonly IPersonRepository _personRepository;
        private readonly IMapper _mapper;

        public GetPersonByIdQueryHandler(IPersonRepository personRepository, IMapper mapper)
        {
            _mapper = mapper;
            _personRepository = personRepository;
        }

        public async Task<PersonDto> Handle(GetPersonByIdQuery query, CancellationToken cancellationToken)
        {
            var person = await _personRepository.GetByIdAsync(query.Id);
            var personDto = _mapper.Map<PersonDto>(person);
            return personDto;
        }
    }
}
