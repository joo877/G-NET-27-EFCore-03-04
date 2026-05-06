using EF_Core_Assignment_4.Config;
using EF_Core_Assignment_4.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Assignment_4
{
    public class EfCoreDbContext : DbContext

    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=.;Database=EFCoreAssignment4Db;Trusted_Connection=True;TrustServerCertificate=True;");

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

            public DbSet<Customer> Customers { get; set; }
            public DbSet<Account> Accounts { get; set; }
            public DbSet<CustomerAccount> CustomerAccounts { get; set; }
            public DbSet<Transaction> Transactions { get; set; }
            public DbSet<Branch> Branches { get; set; }
        public  DbSet<Manager> Managers { get; set; }
    }
}
