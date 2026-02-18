using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PersonalFinanceDashboard.Models
{
    public class Transaction
    {
        public int Id  {get; set; }

        [Required]
        public string Description {get; set;}

        [Required]
        [Range(-1000000, 1000000)]
        public decimal Amount {get; set;} // Negative = expense, Positive = income

        [Required]
        public DateTime Date {get; set;}

        [Required]
        public int BudgetCategoryId {get; set;}

        [ForeignKey("BudgetCategoryId")]
        public BudgetCategory Category {get; set;}
    }
}