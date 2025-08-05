using System;

namespace BudgetTrackerEnterprise.Models
{
    public class BudgetEntry
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime Month { get; set; }
        public string Category { get; set; } = string.Empty;
        public decimal PlannedAmount { get; set; }
        public decimal ActualAmount { get; set; }
    }
}