using DataBaseModels.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Employee> Employees => Set<Employee>();

        #region Master Tables

        public DbSet<Branch> Branches { get; set; }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Lookup> Lookups { get; set; }
        public DbSet<ArticleServicePrice> ArticleServicePrices { get; set; }

        #endregion
        #region Transactions

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<OrderStatusHistory> OrderStatusHistory { get; set; }


        #endregion





    }
}
