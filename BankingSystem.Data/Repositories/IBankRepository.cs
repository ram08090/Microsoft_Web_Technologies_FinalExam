using BankingSystem.Data.Models;

namespace BankingSystem.Data.Repositories
{
    public interface IBankRepository
    {
        IEnumerable<Account> GetAllAccounts();
        Account? GetAccountById(int accountId);
        IEnumerable<Transaction> GetTransactionsByAccountId(int accountId);
        bool Deposit(int accountId, decimal amount, string? description, out string message);
        bool Withdraw(int accountId, decimal amount, string? description, out string message);
    }
}