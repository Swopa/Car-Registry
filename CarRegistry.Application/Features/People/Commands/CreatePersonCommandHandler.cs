using AutoMapper;
using CarRegistry.Application.Interfaces;
using CarRegistry.Domain.Objects;
using MediatR;

namespace CarRegistry.Application.Features.People.Commands
{
    public class CreatePersonCommandHandler : IRequestHandler<CreatePersonCommand, int>
    {
            private readonly IMapper _mapper;
            private readonly IPersonRepository _repository;

            public CreatePersonCommandHandler(IMapper mapper, IPersonRepository repository)
            {
                _mapper = mapper;
                _repository = repository;
            }

            public async Task<int> Handle(CreatePersonCommand request, CancellationToken cancellationToken)
            {
                var personToCreate = _mapper.Map<Person>(request);
                personToCreate.IsActive = true;
                personToCreate.IsDeleted = false;
                await _repository.AddAsync(personToCreate);
                return personToCreate.Id;
            }    
    }
    
}

