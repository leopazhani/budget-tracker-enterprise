using BudgetTrackerEnterprise.Models;
using BudgetTrackerEnterprise.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BudgetTrackerEnterprise.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FundsController : ControllerBase
    {
        private readonly IRepository _repository;

        public FundsController(IRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var username = User.Identity?.Name ?? string.Empty;
            var funds = _repository.GetFunds(username);
            return Ok(funds);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Fund fund)
        {
            if (fund == null)
            {
                return BadRequest();
            }
            var username = User.Identity?.Name ?? string.Empty;
            _repository.AddOrUpdateFund(username, fund);
            return Ok(fund);
        }
    }
}