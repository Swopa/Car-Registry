using CarRegistry.Application.Interfaces;
using CarRegistry.Domain.Objects;
using CarRegistry.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace CarRegistry.Infrastructure.Repositories
{
    public class PersonRepository : IPersonRepository
    {
        protected readonly AppDbContext _context;

        public PersonRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Person> AddAsync(Person person) 
        {
            await _context.People.AddAsync(person);
            await _context.SaveChangesAsync();
            return person;
        }

        public async Task UpdatePersonAsync(Person person)
        {
            _context.Entry(person).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var person = await _context.People.FindAsync(id);
            person.IsDeleted = true;
            person.IsActive = false;
            await _context.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<Person>> GetAllAsync() 
        { 
            return await _context.People
            .Include(p => p.Operations)
                .ThenInclude(op => op.Mark)
            .Include(p => p.Operations)
                .ThenInclude(op => op.Model)
            .Include(p => p.Operations)
                .ThenInclude(op => op.Color)
            .Include(p => p.Operations)
                .ThenInclude(op => op.CarType)
            .Include(p => p.Operations)
                .ThenInclude(op => op.FuelType)
            .Include(p => p.Operations)
                .ThenInclude(op => op.SteeringWheelSide)
            .Include(p => p.Operations)
                .ThenInclude(op => op.OperationType).AsNoTracking().ToListAsync();
        }



        public async Task<IReadOnlyList<Person>> GetAllAsync(int? id, string? name, string? lastName, string? personalNumber, int pageNumber, int pageSize)
        {
            var query = _context.People.AsNoTracking()
            .AsQueryable();

            if (id.HasValue)
            {
                query = query.Where(p => p.Id == id.Value);
            }

            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(p => p.Name == name);
            }

            if (!string.IsNullOrEmpty(lastName))
            {
                query = query.Where(p => p.LastName == lastName);
            }

            if (!string.IsNullOrEmpty(personalNumber))
            {
                query = query.Where(p => p.PersonalNumber == personalNumber);
            }

            return await query.OrderByDescending(o => o.Id).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
        }

        public async Task<Person> GetByIdAsync(int id)
        {
            return await _context.People.FindAsync(id);
        }

        public async Task<bool> IsPersonUniqueAsync(string PersonalNumber, int? curPersonId = null)
        {
            if (string.IsNullOrWhiteSpace(PersonalNumber))
            {
                return true;
            }

            IQueryable<Person> query = _context.People.AsNoTracking();

            if (curPersonId.HasValue)
            {
                query = query.Where(p => p.Id != curPersonId.Value);
            }

            bool exists = await query.AnyAsync(p => p.PersonalNumber == PersonalNumber);

            return !exists;
        }

        public async Task<Person?> FindByPersonalNumberAsync(string personalNumber)
        {
            
            return await _context.People
                .FirstOrDefaultAsync(p => p.PersonalNumber == personalNumber);
        }
    }
}
