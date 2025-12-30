using AutoMapper;
using CarRegistry.Application.Interfaces;
using CarRegistry.Domain.Objects;
using MediatR;

namespace CarRegistry.Application.Features.People.Commands
{
    public class DeletePersonCommandHandler : IRequestHandler<DeletePersonCommand>
    {
        private readonly IMapper _mapper;
        private readonly IPersonRepository _repository;

        public DeletePersonCommandHandler(IMapper mapper, IPersonRepository repository)
        {
            _mapper = mapper;
            _repository = repository;
        }

        //Handle function for response class which calls for repository delete function
        public async Task<Unit> Handle(DeletePersonCommand request, CancellationToken cancellationToken)
        {
            var personToDelete = _mapper.Map<Person>(request);
            await _repository.DeleteAsync(personToDelete.Id);
            return Unit.Value;
        }
    }
}
