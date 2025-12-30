using CarRegistry.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarRegistry.Domain.Objects
{
    public class Operation : EntityStructure
    {
        public string VinCode { get; set; }
        public DateOnly ReleaseYear { get; set; }
        public DateTime CreationYear { get; set; }

        public OperationTypes OperationTypeId { get; set; }
        
        
        public int PersonId { get; set; }
        public int MarkId { get; set; }
        public int ModelId { get; set; }
        public int ColorId { get; set; }
        public int CarTypeId { get; set; }
        public FuelTypes FuelTypeId { get; set; }
        public Side SteeringWheelSideId { get; set; }



        public OperationType OperationType { get; set; }
        
        public Person Person { get; set; }

        public Mark Mark { get; set; }
        public Model Model { get; set; }
        public Color Color { get; set; }
        public CarType CarType { get; set; }
        public FuelType FuelType { get; set; }
        public DrivingWheelSide SteeringWheelSide { get; set; }
    }
}
