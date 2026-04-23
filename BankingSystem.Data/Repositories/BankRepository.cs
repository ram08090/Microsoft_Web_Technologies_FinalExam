using BankingSystem.Data.Data;
using BankingSystem.Data.Enums;
using BankingSystem.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace BankingSystem.Data.Repositories
{
    public class BankRepository : IBankRepository
    {
        private readonly BankingDbContext _context;

        public BankRepository(BankingDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Account> GetAllAccounts()
        {
            return _context.Accounts.Include(a => a.Customer).ToList();
        }

        public Account? GetAccountById(int accountId)
        {
            return _context.Accounts
                .Include(a => a.Customer)
                .Include(a => a.Transactions)
                .FirstOrDefault(a => a.AccountId == accountId);
        }

        public IEnumerable<Transaction> GetTransactionsByAccountId(int accountId)
        {
            return _context.Transactions
                .Where(t => t.AccountId == accountId)
                .OrderByDescending(t => t.TransactionDate)
                .ToList();
        }

        public bool Deposit(int accountId, decimal amount, string? description, out string message)
        {
            if (amount <= 0)
            {
                message = "Amount must be greater than zero";
                return false;
            }

            var account = _context.Accounts.FirstOrDefault(a => a.AccountId == accountId);

            if (account == null)
            {
                message = "Account not found";
                return false;
            }

            account.Balance += amount;

            _context.Transactions.Add(new Transaction
            {
                AccountId = accountId,
                Amount = amount,
                TransactionType = TransactionType.Deposit,
                TransactionDate = DateTime.Now,
                Description = description
            });

            _context.SaveChanges();
            message = "Deposit successful";
            return true;
        }

        public bool Withdraw(int accountId, decimal amount, string? description, out string message)
        {
            if (amount <= 0)
            {
                message = "Amount must be greater than zero";
                return false;
            }

            var account = _context.Accounts.FirstOrDefault(a => a.AccountId == accountId);

            if (account == null)
            {
                message = "Account not found";
                return false;
            }

            if (account.Balance < amount)
            {
                message = "Insufficient funds";
                return false;
            }

            account.Balance -= amount;

            _context.Transactions.Add(new Transaction
            {
                AccountId = accountId,
                Amount = amount,
                TransactionType = TransactionType.Withdrawal,
                TransactionDate = DateTime.Now,
                Description = description
            });

            _context.SaveChanges();
            message = "Withdrawal successful";
            return true;
        }
    }
}