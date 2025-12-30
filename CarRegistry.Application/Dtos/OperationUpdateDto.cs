using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Dtos
{
    public class OperationUpdateDto
    {
        public string? VinCode { get; set; }
        public DateOnly? ReleaseYear { get; set; }
        public string? OperationTypeName { get; set; }

        public string? PersonalNumber { get; set; }
        public string? PersonName { get; set; }
        public string? PersonLastName { get; set; }

        public string? Mark { get; set; }
        public string? Model { get; set; }
        public string? Color { get; set; }
        public string? CarType { get; set; }
        public string? FuelType { get; set; }
        public string? SteeringWheelSide { get; set; }
    }
}
