using CarRegistry.Application.Interfaces;

namespace CarRegistry.Application.Validators.Operations
{
    public class UpdateOperationValidator
    {
        private readonly IOperationRepository _operationRepository;
        private readonly IPersonRepository _personRepository;

        public UpdateOperationValidator(IOperationRepository operationRepository, IPersonRepository personRepository)
        {
            _operationRepository = operationRepository;
            _personRepository = personRepository;


        }
    }
}
