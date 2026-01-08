using CarRegistry.Application.Interfaces;
using CarRegistry.Domain.Objects;
using CarRegistry.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Infrastructure.Repositories
{
    public class ModelRepository : IModelRepository
    {
        protected readonly AppDbContext _context;

        public ModelRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Model> AddAsync(Model model)
        {
            await _context.Models.AddAsync(model);
            await _context.SaveChangesAsync();
            return model;
        }

        public async Task UpdateModelAsync(Model model)
        {
            _context.Entry(model).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<Model>> GetAllAsync()
        {
            return await _context.Models.AsNoTracking().ToListAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var model = await _context.Models.FindAsync(id);
            model.IsDeleted = true;
            model.IsActive = false;
            await _context.SaveChangesAsync();
        }

        public async Task<Model?> FindByNameAsync(string name)
        {
            return await _context.Models
                .FirstOrDefaultAsync(c => c.Name.ToLower() == name.ToLower());
        }

        public async Task<bool> IsUnique(string model, string mark) 
        {
            return await _context.Models.AnyAsync(m => m.Mark.Name.ToLower() == mark.ToLower() && m.Name.ToLower() == model.ToLower());
        }

        public async Task<Model> GetByIdAsync(int id)
        {
            return await _context.Models.Include(o => o.Mark).FirstOrDefaultAsync(o => o.Id == id);
        }
    }
}
