using CarRegistry.Domain.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Interfaces
{
    public interface IMarkRepository
    {
        Task<Mark> AddAsync(Mark mark);
        Task UpdateMarkAsync(Mark mark);
        Task<Mark?> FindByNameAsync(string name);
        Task<Mark> GetByIdAsync(int id);
        Task<IReadOnlyList<Mark>> GetAllAsync();
        Task DeleteAsync(int id);
    }
}
