using DataBaseModels.Enums;
using Infrastructure.Features.LookupsDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public interface ILookupRepository 
    {
        Task<List<LookupDTO>> GetAllAsync();

        Task<LookupDTO?> GetByIdAsync(int id);

        Task<List<LookupDTO>> GetByTypeAsync(
          LookUpTypes lookUpType);

        Task<List<LookupDTO>> GetByParentIdAsync(
            int parentId);

        Task<LookupDTO> CreateAsync(
            LookupDTO dto);

        Task<bool> UpdateAsync(
            int id,
            LookupDTO dto);

        Task<bool> ExistsAsync(int id);
    }
}
