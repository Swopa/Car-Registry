using CarRegistry.Application.Interfaces;
using CarRegistry.Domain.Objects;
using CarRegistry.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace CarRegistry.Infrastructure.Repositories
{
    public class CarTypeRepository : ICarTypeRepository
    {
        protected readonly AppDbContext _context;

        public CarTypeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CarType> AddAsync(CarType type)
        {
            await _context.CarTypes.AddAsync(type);
            await _context.SaveChangesAsync();
            return type;
        }

        public async Task<IReadOnlyList<CarType>> GetAllAsync()
        {
            return await _context.CarTypes.AsNoTracking().ToListAsync();
        }

        public async Task<CarType?> FindByNameAsync(string name)
        {
            
            return await _context.CarTypes
                .FirstOrDefaultAsync(c => c.Type.ToLower() == name.ToLower());
        }

        public async Task DeleteAsync(int id)
        {
            var carType = await _context.CarTypes.FindAsync(id);
            carType.IsDeleted = true;
            carType.IsActive = false;
            await _context.SaveChangesAsync();
        }

        public async Task<CarType> FindOrCreateByNameAsync(string type)
        {
            var existingCarType = await _context.CarTypes.FirstOrDefaultAsync(c => c.Type.ToLower() == type.ToLower());
            if (existingCarType != null) 
            { 
                return existingCarType;
            }

            var newCarType = new CarType 
            { 
                Type = type,
                IsActive = true,
                IsDeleted = false
            };

            await _context.CarTypes.AddAsync(newCarType);
            await _context.SaveChangesAsync();
            return newCarType;
        }

        public async Task UpdateCarTypeAsync(CarType carType)
        {
            _context.Entry(carType).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task<CarType> GetByIdAsync(int id)
        {
            return await _context.CarTypes.FindAsync(id);
        }
    }
}
