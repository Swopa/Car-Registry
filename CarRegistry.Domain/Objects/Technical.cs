using CarRegistry.Domain.Enums;

namespace CarRegistry.Domain.Objects
{
    public class Technical : EntityStructure
    {
        public int ColorId { get; set; }
        public Side SteeringWheelSideId { get; set; }
        public FuelTypes FuelTypeId { get; set; }
        public int CarTypeId { get; set; }



        
        public Color CarColor { get; set; }
        public DrivingWheelSide SteeringWheelSide { get; set; }
        public FuelType FuelType { get; set; }
        public CarType CarType { get; set; }
    }
}
