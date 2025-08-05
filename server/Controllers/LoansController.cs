using BudgetTrackerEnterprise.Models;
using BudgetTrackerEnterprise.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BudgetTrackerEnterprise.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LoansController : ControllerBase
    {
        private readonly IRepository _repository;

        public LoansController(IRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var username = User.Identity?.Name ?? string.Empty;
            var loans = _repository.GetLoans(username);
            return Ok(loans);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Loan loan)
        {
            if (loan == null)
            {
                return BadRequest();
            }
            var username = User.Identity?.Name ?? string.Empty;
            _repository.AddOrUpdateLoan(username, loan);
            return Ok(loan);
        }
    }
}