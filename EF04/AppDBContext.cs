using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EF04.Models;
using Microsoft.EntityFrameworkCore;

namespace EF04
{
    internal class AppDBContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer("Server=.;Database=NationalBank;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Manager> Managers { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<CustomerAccount> CustomerAccounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Branch>()
                .HasOne(b => b.Manager)
                .WithOne(m => m.Branch)
                .HasForeignKey<Branch>(b => b.ManagerID);

            modelBuilder.Entity<CustomerAccount>()
                .HasKey(ca => new { ca.CustomerId, ca.AccountNumber });

            modelBuilder.Entity<CustomerAccount>()
                        .HasOne(ca => ca.Account)
                        .WithMany(a => a.CustomerAccounts)
                        .HasForeignKey(ca => ca.AccountNumber) 
                        .HasPrincipalKey(a => a.AccountNumber);

            modelBuilder.Entity<Manager>().HasData(
                new Manager { Id = 1, FullName = "Salma Elsadek", Email = "Salma@gmail.com", HireDate = DateTime.Now }
            );

            modelBuilder.Entity<Branch>().HasData(
                new Branch { Code = 123, Name = "Cairo Main Branch", ManagerID = 1, Address = "Cairo", PhoneNumber = "0123" }
            );
            modelBuilder.Entity<Account>()
                        .Property(a => a.AccountNumber)
                        .ValueGeneratedNever();
        }
    }
}
