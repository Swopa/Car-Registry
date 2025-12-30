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
    public class FuelTypeRepository : IFuelTypeRepository
    {
        protected readonly AppDbContext _context;

        public FuelTypeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<FuelType?> FindByNameAsync(string name)
        {
            return await _context.FuelTypes
                .FirstOrDefaultAsync(c => c.Type.ToLower() == name.ToLower());
        }
    }
}
