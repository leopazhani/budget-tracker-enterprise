using BudgetTrackerEnterprise.Models;

namespace BudgetTrackerEnterprise.Services
{
    public interface IAuthService
    {
        /// <summary>
        /// Validate the given username and password. Returns a JWT token if the
        /// credentials are valid, otherwise returns null.
        /// </summary>
        string? Authenticate(string username, string password);
    }
}