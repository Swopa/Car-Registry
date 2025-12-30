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
    public class DrivingWheelSideRepository : IDrivingWheelSideRepository
    {
        protected readonly AppDbContext _context;

        public DrivingWheelSideRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DrivingWheelSide?> FindByNameAsync(string name)
        {
            return await _context.DrivingWheelSides
                .FirstOrDefaultAsync(c => c.Type.ToLower() == name.ToLower());
        }
    }
}
