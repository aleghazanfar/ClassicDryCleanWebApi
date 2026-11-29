using Infrastructure.Data;
using Infrastructure.Features.EmployeeManagement;
using Infrastructure.Implementation;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DIConfiguration
{
    public static class ServicesModule
    {

        public static void Register(IServiceCollection services)
        {
            try
            {
                // Register other infrastructure services here, such as repositories, unit of work, etc.
                services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
                services.AddScoped(typeof(ISequenceService), typeof(SequenceService));
                services.AddScoped(typeof(IOrderService), typeof(OrderService));

                // Register feature services
                services.AddScoped<EmployeeService>();
                services.AddScoped<ILookupRepository, LookupRepository>();
                services.AddScoped<IArticleServicePriceRepository, ArticleServicePriceRepository>();

            }
            catch (Exception ex)
            {

                throw;
            }

        }

    }
}
