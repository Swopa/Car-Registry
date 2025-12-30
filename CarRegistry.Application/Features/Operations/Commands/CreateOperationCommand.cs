using CarRegistry.Domain.Enums;
using MediatR;

namespace CarRegistry.Application.Features.Operations.Commands
{
    public class CreateOperationCommand : IRequest<int>
    {
        public string VinCode { get; set; }
        public DateOnly ReleaseYear { get; set; }
        public OperationTypes OperationTypeId { get; set; }

        public string PersonName { get; set; }
        public string PersonLastName { get; set; }
        public string PersonalNumber { get; set; }
        public DateTime BirthDate { get; set; }


        public string Mark { get; set; }
        public string Model { get; set; }
        public string ColorName { get; set; } 
        public string CarTypeName { get; set; } 
        public string FuelTypeName { get; set; } 
        public string SteeringWheelSideName { get; set; } 

    }
}
