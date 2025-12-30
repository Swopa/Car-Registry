using CarRegistry.Application.Interfaces;
using CarRegistry.Domain.Objects;
using CarRegistry.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace CarRegistry.Infrastructure.Repositories
{
    public class TechnicalRepository : ITechnicalRepository
    {

        private readonly AppDbContext _context;

        public TechnicalRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Technical> AddAsync(Technical technical)
        {
            await _context.TechnicalInfo.AddAsync(technical);
            await _context.SaveChangesAsync();
            return technical;
        }

        public async Task DeleteAsync(int id)
        {
            var technical = await _context.TechnicalInfo.FindAsync(id);
            technical.IsDeleted = true;
            await _context.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<Technical>> GetAllAsync()
        {
            return await _context.TechnicalInfo.AsNoTracking()
                .Include(t => t.CarColor)
                .Include(t => t.SteeringWheelSide)
                .Include(t => t.FuelType)
                .Include(t => t.CarType)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Technical>> GetAllAsync(int? id, string? color, string? drivingWheelSide, string? fuelType, string? carType)
        {
            var query = _context.TechnicalInfo
                .Include(t => t.CarColor)
                .Include(t => t.SteeringWheelSide)
                .Include(t => t.FuelType)
                .Include(t => t.CarType).AsQueryable();

            if (id.HasValue) 
            {
                query = query.Where(t => t.Id == id.Value);
            }
            if (color is not null) 
            {
                query = query.Where(t => t.CarColor.Type == color);
            }
            if (drivingWheelSide is not null) 
            {
                query = query.Where(t => t.SteeringWheelSide.Type == drivingWheelSide);
            }
            if (fuelType is not null) 
            {
                query = query.Where(t => t.FuelType.Type == fuelType);
            }
            if (carType is not null)
            {
                query = query.Where(t => t.FuelType.Type == color);
            }

            return await query.ToListAsync();
        }

        public async Task<Technical> GetByIdAsync(int id)
        {
            return await _context.TechnicalInfo.FindAsync(id);
        }

        public async Task UpdateTechnical(Technical technical) 
        {
            _context.Entry(technical).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}
