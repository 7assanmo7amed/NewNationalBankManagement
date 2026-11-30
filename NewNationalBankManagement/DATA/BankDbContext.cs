using Microsoft.EntityFrameworkCore;
using NewNationalBankManagement.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace NewNationalBankManagement.DATA
{
    public class BankDbContext : DbContext
    {
        public BankDbContext(DbContextOptions<BankDbContext> options)
            : base(options)
        {
        }

        public DbSet<Branch> Branches { get; set; }
        public DbSet<Manager> Managers { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<CustomerAccount> CustomerAccounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Branch Configuration
            modelBuilder.Entity<Branch>()
                .HasKey(b => b.Code);

            modelBuilder.Entity<Branch>()
                .Property(b => b.Code)
                .HasMaxLength(10);

            modelBuilder.Entity<Branch>()
                .Property(b => b.Name)
                .IsRequired()
                .HasMaxLength(100);

            // Manager Configuration
            modelBuilder.Entity<Manager>()
                .HasKey(m => m.Id);

            modelBuilder.Entity<Branch>()
                .HasOne(b => b.Manager)
                .WithOne(m => m.Branch)
                .HasForeignKey<Manager>(m => m.BranchCode);

            modelBuilder.Entity<Manager>()
                .HasIndex(m => m.BranchCode)
                .IsUnique();

            // Account Configuration
            modelBuilder.Entity<Account>()
                .HasKey(a => a.AccountNumber);

            modelBuilder.Entity<Account>()
                .HasOne(a => a.Branch)
                .WithMany(b => b.Accounts)
                .HasForeignKey(a => a.BranchCode);

            // Customer Configuration
            modelBuilder.Entity<Customer>()
                .HasKey(c => c.Id);

            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.NationalId)
                .IsUnique();

            // CustomerAccount Configuration
            modelBuilder.Entity<CustomerAccount>()
                .HasKey(ca => new
                {
                    ca.AccountNumber,
                    ca.CustomerId
                });

            modelBuilder.Entity<CustomerAccount>()
                .HasOne(ca => ca.Account)
                .WithMany(a => a.CustomerAccounts)
                .HasForeignKey(ca => ca.AccountNumber);

            modelBuilder.Entity<CustomerAccount>()
                .HasOne(ca => ca.Customer)
                .WithMany(c => c.CustomerAccounts)
                .HasForeignKey(ca => ca.CustomerId);

            // Transaction Configuration
            modelBuilder.Entity<Transaction>()
                .HasKey(t => t.TransactionNumber);

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Account)
                .WithMany(a => a.Transactions)
                .HasForeignKey(t => t.AccountNumber);
        }
    }
}
