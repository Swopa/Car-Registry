using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CarRegistry.Application.Features.Technicals.CarTypes.Commands
{
    public class UpdateCarTypeCommand : IRequest
    {

        [JsonIgnore]
        public int Id { get; set; }
        public string? CarType { get; set; }

        public void SetId(int id)
        {
            Id = id;

        }
    }
}
