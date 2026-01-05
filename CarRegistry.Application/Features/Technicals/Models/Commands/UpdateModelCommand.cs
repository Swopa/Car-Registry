using MediatR;
using System.Text.Json.Serialization;

namespace CarRegistry.Application.Features.Technicals.Models.Commands
{
    public class UpdateModelCommand : IRequest
    {
        [JsonIgnore]
        public int Id { get; set; }
        public string? model { get; set; }
        public string? mark { get; set; }

        public void SetId(int id)
        {
            Id = id;
        }
    }
}
