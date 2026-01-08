using CarRegistry.Application.Interfaces;
using CarRegistry.Domain.Objects;
using CarRegistry.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace CarRegistry.Infrastructure.Repositories
{
    public class MarkRepository : IMarkRepository
    {
        protected readonly AppDbContext _context;

        public MarkRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Mark> AddAsync(Mark mark)
        {
            await _context.Marks.AddAsync(mark);
            await _context.SaveChangesAsync();
            return mark;
        }

        public async Task UpdateMarkAsync(Mark mark)
        {
            _context.Entry(mark).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task<Mark> GetByIdAsync(int id)
        {
            return await _context.Marks.FindAsync(id);
        }

        public async Task<IReadOnlyList<Mark>> GetAllAsync()
        {
            return await _context.Marks.AsNoTracking().ToListAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var mark = await _context.Marks.FindAsync(id);
            mark.IsDeleted = true;
            mark.IsActive = false;
            await _context.SaveChangesAsync();
        }

        public async Task<Mark?> FindByNameAsync(string name)
        {
            return await _context.Marks
                .FirstOrDefaultAsync(c => c.Name.ToLower() == name.ToLower());
        }
    }
}
