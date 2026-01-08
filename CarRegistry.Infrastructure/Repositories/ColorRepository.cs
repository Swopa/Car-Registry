using CarRegistry.Application.Interfaces;
using CarRegistry.Domain.Objects;
using CarRegistry.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace CarRegistry.Infrastructure.Repositories
{
    public class ColorRepository : IColorRepository
    {
        protected readonly AppDbContext _context;

        public ColorRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Color> AddAsync(Color color)
        {
            await _context.Colors.AddAsync(color);
            await _context.SaveChangesAsync();
            return color;
        }

        public async Task<IReadOnlyList<Color>> GetAllAsync()
        {
            return await _context.Colors.AsNoTracking().ToListAsync();
        }

        public async Task<Color?> FindByNameAsync(string name)
        {
            return await _context.Colors
                .FirstOrDefaultAsync(c => c.Type.ToLower() == name.ToLower());
        }
        public async Task DeleteAsync(int id)
        {
            var color = await _context.Colors.FindAsync(id);
            color.IsDeleted = true;
            color.IsActive = false;
            await _context.SaveChangesAsync();
        }

        public async Task<Color> GetByIdAsync(int id)
        {
            return await _context.Colors.FindAsync(id);
        }

        public async Task UpdateColorAsync(Color color)
        {
            _context.Entry(color).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task<Color> FindOrCreateByNameAsync(string name)
        {
            var existingColor = await _context.Colors.FirstOrDefaultAsync(c => c.Type.ToLower() == name.ToLower());

            if (existingColor != null) 
            {
                return existingColor;
            }

            var newColor = new Color
            {
                Type = name,
                IsActive = true,
                IsDeleted = false
            };

            await _context.Colors.AddAsync(newColor);
            await _context.SaveChangesAsync();

            return newColor;
        }
    }
}
