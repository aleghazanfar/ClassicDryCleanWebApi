using DataBaseModels.Entities;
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
    public class ArticleServicePriceRepository : IArticleServicePriceRepository
    {
        private readonly AppDbContext _context;

        public ArticleServicePriceRepository(
            AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<ArticleServicePriceDTO>> GetAllAsync()
        {
            var servicesList = from a in _context.ArticleServicePrices
                               join s in _context.Lookups on a.ServiceId equals s.Id
                               join c in _context.Lookups on a.ArticleId equals c.Id
                               join p in _context.Lookups on c.ParentId equals p.Id
                               where a.IsActive && s.IsActive
                               select new ArticleServicePriceDTO
                               {
                                   Id = a.Id,
                                   ArticleId = a.ArticleId,
                                   ServiceId = a.ServiceId,
                                   CategoryName = p.Name,
                                   ArticleName = c.Name,
                                   ServiceName = s.Name,
                                   Price = a.Price,
                                   IsLocked = a.IsLocked,
                                   IsActive = a.IsActive
                               };
            return await servicesList.ToListAsync();
        }
        public async Task<ArticleServicePriceDTO?> GetByIdAsync(int id)
        {
            var articleService = from a in _context.ArticleServicePrices
                                 join c in _context.Lookups on a.ArticleId equals c.Id
                                 where a.Id == id && a.IsActive
                                 select new ArticleServicePriceDTO
                                 {
                                     Id = a.Id,
                                     CategoryId = c.ParentId,
                                     ArticleId = a.ArticleId,
                                     ServiceId = a.ServiceId,
                                     Price = a.Price,
                                     IsLocked = a.IsLocked,
                                     IsActive = a.IsActive
                                 };
            return await articleService.FirstOrDefaultAsync();
        }

        public async Task<List<ArticleServicePriceDTO>> GetByArticleIdAsync(int articleId)
        {
            var servicesList = from a in _context.ArticleServicePrices
                               join s in _context.Lookups on a.ServiceId equals s.Id
                               join c in _context.Lookups on a.ArticleId equals c.Id
                               join p in _context.Lookups on c.ParentId equals p.Id
                               where a.IsActive && s.IsActive && a.ArticleId == articleId
                               select new ArticleServicePriceDTO
                               {
                                   Id = a.Id,
                                   ArticleId = a.ArticleId,
                                   ServiceId = a.ServiceId,
                                   CategoryName = p.Name,
                                   ArticleName = c.Name,
                                   ServiceName = s.Name,
                                   Price = a.Price,
                                   IsLocked = a.IsLocked,
                                   IsActive = a.IsActive
                               };
            return await servicesList.ToListAsync();
        }

        public async Task<ArticleServicePriceDTO?>
            GetByArticleAndServiceAsync(
                int articleId,
                int serviceId)
        {
            var servicesList = from a in _context.ArticleServicePrices
                               //join s in _context.Lookups on a.ServiceId equals s.Id
                               //join c in _context.Lookups on a.ArticleId equals c.Id
                               //join p in _context.Lookups on c.ParentId equals p.Id
                               where a.IsActive && a.ArticleId == articleId && a.ServiceId == serviceId
                               select new ArticleServicePriceDTO
                               {
                                   Id = a.Id,
                                   ArticleId = a.ArticleId,
                                   ServiceId = a.ServiceId,
                                   Price = a.Price,
                                   IsLocked = a.IsLocked,
                                   IsActive = a.IsActive
                               };
            return await servicesList.FirstOrDefaultAsync();
        }

        public async Task<ArticleServicePriceDTO> CreateAsync(ArticleServicePriceDTO dto)
        {
            var result = _context.ArticleServicePrices.Where(x => x.ArticleId == dto.ArticleId && x.ServiceId == dto.ServiceId).FirstOrDefault();
            if (result == null)
            {
                result = new ArticleServicePrice();
                result.CreatedOn = DateTime.Now;
                _context.ArticleServicePrices.Add(result);
            }
            result.Price = dto.Price;
            result.IsLocked = dto.IsLocked;
            result.IsActive = true;
            result.ArticleId = dto.ArticleId;
            result.ServiceId = dto.ServiceId;
            await _context.SaveChangesAsync();

            return dto;
        }

        public async Task<bool> UpdateAsync(
            int id,
            ArticleServicePriceDTO dto)
        {
            var entity = await _context.ArticleServicePrices
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
                return false;

            entity.Price = dto.Price;
            entity.IsLocked = dto.IsLocked;
            entity.IsActive = dto.IsActive;
            // entity.ModifiedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }


    }
}
