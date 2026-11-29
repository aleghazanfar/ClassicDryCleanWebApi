using DataBaseModels.Entities;
using DataBaseModels.Enums;
using Infrastructure.Data;
using Infrastructure.Features.LookupsDTO;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Implementation
{
    public class LookupRepository : ILookupRepository
    {
        private readonly AppDbContext _context;

        public LookupRepository(AppDbContext context)
        {
            _context = context;
        }

        // Get all active and inactive lookup records.
        public async Task<List<LookupDTO>> GetAllAsync()
        {
            return await _context.Lookups
                .AsNoTracking()
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.Name)
                .Select(x => new LookupDTO
                {
                    Id = x.Id,
                    ParentId = x.ParentId,
                    Name = x.Name,
                    LookUpType = x.LookUpType,
                    IsActive = x.IsActive,
                    SortOrder = x.SortOrder
                })
                .ToListAsync();
        }

        // Get a lookup record by ID.
        public async Task<LookupDTO?> GetByIdAsync(int id)
        {
            return await _context.Lookups
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new LookupDTO
                {
                    Id = x.Id,
                    ParentId = x.ParentId,
                    Name = x.Name,
                    LookUpType = x.LookUpType,
                    IsActive = x.IsActive,
                    SortOrder = x.SortOrder
                })
                .FirstOrDefaultAsync();
        }

        // Get lookups Types.
        public async Task<List<LookupDTO>> GetByTypeAsync(LookUpTypes lookUpType)
        {
            return await _context.Lookups
                .AsNoTracking()
                .Where(x => x.LookUpType == lookUpType)
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.Name)
                .Select(x => new LookupDTO
                {
                    Id = x.Id,
                    ParentId = x.ParentId,
                    Name = x.Name,
                    LookUpType = x.LookUpType,
                    IsActive = x.IsActive,
                    SortOrder = x.SortOrder
                })
                .ToListAsync();
        }

        // Get child records for a selected parent.
        public async Task<List<LookupDTO>> GetByParentIdAsync(
            int parentId)
        {
            return await _context.Lookups
                .AsNoTracking()
                .Where(x => x.ParentId == parentId)
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.Name)
                .Select(x => new LookupDTO
                {
                    Id = x.Id,
                    ParentId = x.ParentId,
                    Name = x.Name,
                    LookUpType = x.LookUpType,
                    IsActive = x.IsActive,
                    SortOrder = x.SortOrder
                })
                .ToListAsync();
        }

        // Create a lookup record.
        public async Task<LookupDTO> CreateAsync(
            LookupDTO dto)
        {
            var entity = new Lookup
            {
                ParentId = dto.ParentId,
                Name = dto.Name.Trim(),
                LookUpType = dto.LookUpType,
                IsActive = dto.IsActive,
                SortOrder = dto.SortOrder
            };

            await _context.Lookups.AddAsync(entity);

            await _context.SaveChangesAsync();

            dto.Id = entity.Id;

            return new LookupDTO
            {
                Id = entity.Id,
                ParentId = entity.ParentId,
                Name = entity.Name,
                LookUpType = entity.LookUpType,
                IsActive = entity.IsActive,
                SortOrder = entity.SortOrder
            };
        }

        // Update general lookup information.
        public async Task<bool> UpdateAsync(
            int id,
            LookupDTO dto)
        {
            var entity = await _context.Lookups
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
            {
                return false;
            }

            entity.Name = dto.Name.Trim();
            entity.ParentId = dto.ParentId;
            entity.SortOrder = dto.SortOrder;
            entity.IsActive = dto.IsActive;

            // Deliberately do not update:
            // entity.Price
            // entity.IsLocked
            // entity.LookUpType

            await _context.SaveChangesAsync();

            return true;
        }

        // Check whether a lookup record exists.
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Lookups
                .AnyAsync(x => x.Id == id);
        }
        private static void ValidateLookupType(
        LookUpTypes lookUpType)
        {
            if (!Enum.IsDefined(typeof(LookUpTypes), lookUpType))
            {
                throw new ArgumentException(
                    "Invalid lookup type.");
            }
        }
    }
}
