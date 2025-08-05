using System;

namespace BudgetTrackerEnterprise.Models
{
    public class Loan
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Lender { get; set; } = string.Empty;
        public decimal Principal { get; set; }
        public decimal Outstanding { get; set; }
    }
}