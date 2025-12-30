using MediatR;
using System.Text.Json.Serialization;

namespace CarRegistry.Application.Features.People.Commands
{
    public class UpdatePersonCommand : IRequest
    {
        [JsonIgnore]
        public int id { get; set; }

        public string? name { get; set; }

        public string? lastName { get; set; }

        public string? personalNumber { get; set; }

        public DateTime? birthDate { get; set; }

        public void SetId(int Id)
        {
            id = Id;
        }
    }
}
