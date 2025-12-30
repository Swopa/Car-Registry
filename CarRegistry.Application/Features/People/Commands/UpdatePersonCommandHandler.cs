using CarRegistry.Application.Interfaces;
using MediatR;

namespace CarRegistry.Application.Features.People.Commands
{
    public class UpdatePersonCommandHandler : IRequestHandler<UpdatePersonCommand>
    {
        private readonly IPersonRepository _repository;

        public UpdatePersonCommandHandler(IPersonRepository repository)
        {

            _repository = repository;
        }

        public async Task<Unit> Handle(UpdatePersonCommand request, CancellationToken cancellationToken)
        {

            var personToUpdate = await _repository.GetByIdAsync(request.id);

            if (personToUpdate is null)
            {
                throw new System.Exception($"Person with id {request.id} was not found.");
            }

            if (request.name != null)
            {
                personToUpdate.Name = request.name;
            }
            if (request.lastName != null)
            {
                personToUpdate.LastName = request.lastName;
            }
            if (request.personalNumber != null)
            {
                personToUpdate.PersonalNumber = request.personalNumber;
            }
            if (request.birthDate != null)
            {
                personToUpdate.BirthDate = (DateTime)request.birthDate;
            }
            

            await _repository.UpdatePersonAsync(personToUpdate);
            return Unit.Value;
        }
    }
}
