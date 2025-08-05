using BudgetTrackerEnterprise.Models;
using BudgetTrackerEnterprise.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BudgetTrackerEnterprise.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BudgetController : ControllerBase
    {
        private readonly IRepository _repository;

        public BudgetController(IRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var username = User.Identity?.Name ?? string.Empty;
            var budgets = _repository.GetBudgets(username);
            return Ok(budgets);
        }

        [HttpPost]
        public IActionResult Post([FromBody] BudgetEntry entry)
        {
            if (entry == null)
            {
                return BadRequest();
            }
            var username = User.Identity?.Name ?? string.Empty;
            _repository.AddBudget(username, entry);
            return Ok(entry);
        }
    }
}