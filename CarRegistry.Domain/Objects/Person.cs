namespace CarRegistry.Domain.Objects
{
    public class Person : EntityStructure
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public string PersonalNumber { get; set; }
        public DateTime BirthDate { get; set; }

        public virtual ICollection<Operation> Operations { get; set; } = new List<Operation>();
    }
}
