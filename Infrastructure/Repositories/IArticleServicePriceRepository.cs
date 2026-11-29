using Infrastructure.Features.LookupsDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public interface IArticleServicePriceRepository
    {
        Task<List<ArticleServicePriceDTO>> GetAllAsync();

        Task<ArticleServicePriceDTO?> GetByIdAsync(int id);

        Task<List<ArticleServicePriceDTO>> GetByArticleIdAsync(
            int articleId);

        Task<ArticleServicePriceDTO?> GetByArticleAndServiceAsync(
            int articleId,
            int serviceId);

        Task<ArticleServicePriceDTO> CreateAsync(
            ArticleServicePriceDTO dto);

        Task<bool> UpdateAsync(
            int id,
            ArticleServicePriceDTO dto);
    }
}
