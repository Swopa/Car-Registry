using CarRegistry.Domain.Objects;

namespace CarRegistry.Application.Dtos
{
    public class PersonDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string PersonalNumber { get; set; }
        public List<OperationDto> Operations { get; set; }
    }
}
