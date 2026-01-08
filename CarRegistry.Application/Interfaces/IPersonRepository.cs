using CarRegistry.Domain.Objects;

namespace CarRegistry.Application.Interfaces
{
    public interface IPersonRepository
    {
        Task<IReadOnlyList<Person>> GetAllAsync();
        Task<IReadOnlyList<Person>> GetAllAsync(int? id, string? name, string? lastName, string? personalNumber, int pageNumber, int pageSize);
        Task<Person> AddAsync(Person person);
        Task UpdatePersonAsync(Person person);
        Task<Person?> FindByPersonalNumberAsync(string personalNumber);
        Task DeleteAsync(int id);
        Task<Person> GetByIdAsync(int id);
        Task<bool> IsPersonUniqueAsync(string PersonalNumber, int? curPersonId = null);
    }
}
