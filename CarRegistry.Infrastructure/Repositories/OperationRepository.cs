using CarRegistry.Application.Interfaces;
using CarRegistry.Domain.Enums;
using CarRegistry.Domain.Objects;
using CarRegistry.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;
using System;

namespace CarRegistry.Infrastructure.Repositories
{
    public class OperationRepository : IOperationRepository
    {
        protected readonly AppDbContext _context;

        public OperationRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Operation> AddAsync(Operation operation)
        {
            await _context.Operations.AddAsync(operation);
            await _context.SaveChangesAsync();
            return operation;
        }

        public async Task<IReadOnlyList<Operation>> GetAllAsync(
                string? vinCode,
                string? operationType,
                DateOnly? creationDate,
                int? releaseYear,

                int? personId,
                string? personalNumber,
                string? personName,
                string? personLastName,

                string? mark,
                string? model,
                string? colorName,
                string? carType,
                string? fuelType,
                string? steeringWheelSide,
                int pageNumber,
                int pageSize)
        {
            var query = _context.Operations
                .Include(o => o.OperationType)
                .Include(o => o.Person)
                .Include(o => o.Mark)
                .Include(o => o.Model)
                .Include(o => o.CarType)
                .Include(o => o.Color)
                .Include(o => o.FuelType)
                .Include(o => o.SteeringWheelSide)
                .AsQueryable();

            //
            if (vinCode is not null) 
            {
                query = query.Where(o => o.VinCode == vinCode);
            }
            if (operationType is not null) 
            {
                query = query.Where(o => o.OperationType.OperationName == operationType);
            }
            if (creationDate.HasValue)
            {
                DateTime startOfDayUnspecified = creationDate.Value.ToDateTime(TimeOnly.MinValue);
                DateTime startOfDayUtc = startOfDayUnspecified.ToUniversalTime();
                DateTime startOfNextDayUtc = startOfDayUtc.AddDays(1);

                query = query.Where(o => o.CreationYear >= startOfDayUtc && o.CreationYear < startOfNextDayUtc);
            }
            if (releaseYear.HasValue) 
            {
                query = query.Where(o => o.ReleaseYear.Year == releaseYear.Value);
            }

            //
            if (personId.HasValue) 
            {
                query = query.Where(o => o.Person.Id == personId.Value);
            }
            if (personalNumber is not null) 
            {
                query = query.Where(o => o.Person.PersonalNumber == personalNumber);
            }
            if (personName is not null) 
            {
                query = query.Where(o => o.Person.Name == personName);
            }
            if (personLastName is not null) 
            {
                query = query.Where(o => o.Person.LastName == personLastName);
            }


            //
            if (mark is not null) 
            {
                query = query.Where(o => o.Mark.Name == mark);
            }
            if (model is not null) 
            {
                query = query.Where(o => o.Model.Name == model);
            }
            if (colorName is not null) 
            {
                query = query.Where(o => o.Color.Type == colorName);
            }
            if (carType is not null) 
            {
                query = query.Where(o => o.CarType.Type == carType);
            }
            if (fuelType is not null) 
            {
                query = query.Where(o => o.FuelType.Type == fuelType);
            }
            if (steeringWheelSide is not null) 
            {
                query = query.Where(o => o.SteeringWheelSide.Type == steeringWheelSide);
            }

            var result = await query.OrderByDescending(o => o.Id).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return result;
        }

        public async Task<Operation> GetByIdAsync(int id) 
        {
            return await _context.Operations.Include(o => o.Person).FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task UpdateAsync(Operation operation) 
        { 
            await _context.SaveChangesAsync();
        }

        public async Task<Operation?> GetFullOperationByIdAsync(int id)
        {
            return await _context.Operations
                .Include(o => o.Person)
                .Include(o => o.OperationType)
                .FirstOrDefaultAsync(o => o.Id == id);
        }


        public async Task DeleteAsync(int id)
        {
            var operation = await _context.Operations.FindAsync(id);
            operation.IsDeleted = true;
            operation.IsActive = false;
            await _context.SaveChangesAsync();
        }

        public async Task DeactivateAsync(int id)
        {
            var operation = await _context.Operations.FindAsync(id);
            operation.IsActive = !operation.IsActive;
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DoesOperationExistAsync(string vinCode, int personId, OperationTypes operationTypeId)
        {
            return await _context.Operations
                .AnyAsync(o =>
                    o.VinCode.ToLower() == vinCode.ToLower() &&
                    o.PersonId == personId &&
                    o.OperationTypeId == operationTypeId && o.IsActive);
        }
    }
}
