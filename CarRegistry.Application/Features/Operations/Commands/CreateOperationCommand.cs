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


        public int MarkId { get; set; }
        public int ModelId { get; set; }
        public int ColorId { get; set; } 
        public int CarTypeId { get; set; } 
        public int FuelTypeId { get; set; } 
        public int SteeringWheelSideId { get; set; } 

    }
}
