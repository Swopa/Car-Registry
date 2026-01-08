using CarRegistry.Domain.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Interfaces
{
    public interface IModelRepository
    {
        Task<Model> AddAsync(Model model);
        Task UpdateModelAsync(Model model);
        Task<Model?> FindByNameAsync(string name);
        Task<bool> IsUnique(string model, string mark);
        Task<Model> GetByIdAsync(int id);
        Task<IReadOnlyList<Model>> GetAllAsync();
        Task DeleteAsync(int id);
    }
}
