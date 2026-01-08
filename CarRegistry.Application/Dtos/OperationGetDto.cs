using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Dtos
{
    public class OperationGetDto
    {
        public int Id { get; set; }
        public string VinCode { get; set; }
        public DateOnly ReleaseYear { get; set; }
        public DateTime CreationYear { get; set; }
        public string OperationType { get; set; }


        public PersonDto Person { get; set; }

        public string Mark { get; set; }
        public string Model { get; set; }
        public string Color { get; set; }
        public string CarType { get; set; }
        public string FuelType { get; set; }
        public string SteeringWheelSide { get; set; }
    }
}
