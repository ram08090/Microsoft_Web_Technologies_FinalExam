using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BankingSystem.Data.Enums;

namespace BankingSystem.Data.Models
{
    public class Transaction
    {
        [Key]
        public int TransactionId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required]
        public TransactionType TransactionType { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.Now;

        public int AccountId { get; set; }
        public Account? Account { get; set; }

        [StringLength(200)]
        public string? Description { get; set; }
    }
}