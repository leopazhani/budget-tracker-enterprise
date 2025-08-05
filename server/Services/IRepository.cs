using BudgetTrackerEnterprise.Models;
using System;
using System.Collections.Generic;

namespace BudgetTrackerEnterprise.Services
{
    public interface IRepository
    {
        IEnumerable<BudgetEntry> GetBudgets(string username);
        void AddBudget(string username, BudgetEntry entry);

        IEnumerable<Fund> GetFunds(string username);
        void AddOrUpdateFund(string username, Fund fund);

        IEnumerable<Loan> GetLoans(string username);
        void AddOrUpdateLoan(string username, Loan loan);
    }
}