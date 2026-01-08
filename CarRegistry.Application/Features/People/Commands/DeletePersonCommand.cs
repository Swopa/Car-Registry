using MediatR;
using System.Text.Json.Serialization;

namespace CarRegistry.Application.Features.People.Commands
{
    public class DeletePersonCommand : IRequest
    {
        [JsonIgnore]
        public int id { get; set; }

        public void SetId(int Id)
        {
            id = Id;
        }
    }
}
