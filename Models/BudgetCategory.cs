using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PersonalFinanceDashboard.Models
{
    public class BudgetCategory
    {
        public int Id {get; set; }

        [Required]
        public string Name {get; set; }  // e.g., "Groceries", "Rent", "Entertainment"

        public decimal MonthlyLimit {get; set; } // Optional budget limit for the category

        public List<Transaction> Transactions {get; set; } // Navigation property
    }
}