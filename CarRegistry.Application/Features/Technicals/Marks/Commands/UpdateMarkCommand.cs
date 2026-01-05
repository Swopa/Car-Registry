using MediatR;
using System.Text.Json.Serialization;

namespace CarRegistry.Application.Features.Technicals.Marks.Commands
{
    public class UpdateMarkCommand : IRequest
    {
        [JsonIgnore]
        public int Id { get; set; }
        public string Name { get; set; }

        public void SetId(int id)
        {
            Id = id;
        }
    }
}
