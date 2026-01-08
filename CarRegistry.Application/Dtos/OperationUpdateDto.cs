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
        public int? OperationTypeId { get; set; }

        public string? PersonalNumber { get; set; }
        public string? PersonName { get; set; }
        public string? PersonLastName { get; set; }

        public int? MarkId { get; set; }
        public int? ModelId { get; set; }
        public int? ColorId { get; set; }
        public int? CarTypeId { get; set; }
        public int? FuelTypeId { get; set; }
        public int? SteeringWheelSideId { get; set; }
    }
}
