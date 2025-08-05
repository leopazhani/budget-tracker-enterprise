using System;

namespace BudgetTrackerEnterprise.Models
{
    public class Fund
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public decimal Balance { get; set; }
    }
}