using BankingSystem.Data.Models;
using BankingSystem.Data.Enums;
using Microsoft.EntityFrameworkCore;

namespace BankingSystem.Data.Data
{
    public class BankingDbContext : DbContext
    {
        public BankingDbContext(DbContextOptions<BankingDbContext> options) : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Account>()
                .HasIndex(a => a.AccountNumber)
                .IsUnique();

            modelBuilder.Entity<Customer>()
                .HasMany(c => c.Accounts)
                .WithOne(a => a.Customer)
                .HasForeignKey(a => a.CustomerId);

            modelBuilder.Entity<Account>()
                .HasMany(a => a.Transactions)
                .WithOne(t => t.Account)
                .HasForeignKey(t => t.AccountId);

            modelBuilder.Entity<Customer>().HasData(
                new Customer
                {
                    CustomerId = 1,
                    FirstName = "YourFirst",
                    LastName = "YourLast",
                    Email = "your@email.com"
                },
                new Customer
                {
                    CustomerId = 2,
                    FirstName = "Bob",
                    LastName = "Smith",
                    Email = "bob.smith@email.com"
                }
            );

            modelBuilder.Entity<Account>().HasData(
                new Account
                {
                    AccountId = 1,
                    AccountNumber = "ACC-10001",
                    Balance = 5000.00m,
                    AccountType = AccountType.Checking,
                    CustomerId = 1
                },
                new Account
                {
                    AccountId = 2,
                    AccountNumber = "ACC-10002",
                    Balance = 12000.00m,
                    AccountType = AccountType.Savings,
                    CustomerId = 1
                },
                new Account
                {
                    AccountId = 3,
                    AccountNumber = "ACC-10003",
                    Balance = 3500.00m,
                    AccountType = AccountType.Checking,
                    CustomerId = 2
                },
                new Account
                {
                    AccountId = 4,
                    AccountNumber = "ACC-10004",
                    Balance = 8000.00m,
                    AccountType = AccountType.Savings,
                    CustomerId = 2
                }
            );
        }
    }
}