using BudgetTrackerEnterprise.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace BudgetTrackerEnterprise.Services
{
    /// <summary>
    /// Simple thread‑safe in‑memory repository. Data is stored per‑user. This is
    /// intended for demo purposes only. Replace with a persistent store in
    /// production.
    /// </summary>
    public class InMemoryRepository : IRepository
    {
        private readonly ConcurrentDictionary<string, List<BudgetEntry>> _budgets = new();
        private readonly ConcurrentDictionary<string, List<Fund>> _funds = new();
        private readonly ConcurrentDictionary<string, List<Loan>> _loans = new();

        public IEnumerable<BudgetEntry> GetBudgets(string username)
        {
            return _budgets.GetOrAdd(username, _ => new List<BudgetEntry>());
        }

        public void AddBudget(string username, BudgetEntry entry)
        {
            var list = _budgets.GetOrAdd(username, _ => new List<BudgetEntry>());
            list.Add(entry);
        }

        public IEnumerable<Fund> GetFunds(string username)
        {
            return _funds.GetOrAdd(username, _ => new List<Fund>());
        }

        public void AddOrUpdateFund(string username, Fund fund)
        {
            var list = _funds.GetOrAdd(username, _ => new List<Fund>());
            var existingIndex = list.FindIndex(f => f.Id == fund.Id);
            if (existingIndex >= 0)
            {
                list[existingIndex] = fund;
            }
            else
            {
                list.Add(fund);
            }
        }

        public IEnumerable<Loan> GetLoans(string username)
        {
            return _loans.GetOrAdd(username, _ => new List<Loan>());
        }

        public void AddOrUpdateLoan(string username, Loan loan)
        {
            var list = _loans.GetOrAdd(username, _ => new List<Loan>());
            var existingIndex = list.FindIndex(l => l.Id == loan.Id);
            if (existingIndex >= 0)
            {
                list[existingIndex] = loan;
            }
            else
            {
                list.Add(loan);
            }
        }
    }
}