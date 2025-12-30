using MediatR;
using System.Text.Json.Serialization;

namespace CarRegistry.Application.Features.Technicals.Colors.Commands
{
    public class UpdateColorCommand : IRequest
    {
        [JsonIgnore]
        public int Id { get; set; }
        public string Type { get; set; }

        public void SetId(int id) 
        {
            Id = id;

        }
    }
}
