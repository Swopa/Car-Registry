using CarRegistry.Domain.Enums;

namespace CarRegistry.Application.Dtos
{
    public class OperationDto
    {
        public int Id { get; set; }
        public string VinCode { get; set; }
        public DateOnly ReleaseYear { get; set; }
        public DateTime CreationYear { get; set; }
        public int OperationTypeId { get; set; }

        
        public PersonDto Person { get; set; }

        public int MarkId { get; set; }
        public int ModelId { get; set; }
        public int ColorId { get; set; }
        public int CarTypeId { get; set; }
        public int FuelTypeId { get; set; }
        public int SteeringWheelSideId { get; set; }

    }
}
