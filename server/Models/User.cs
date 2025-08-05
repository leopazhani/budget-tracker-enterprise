namespace BudgetTrackerEnterprise.Models
{
    // Simple user model. In a real application you would use ASP.NET Core Identity
    // or another fully featured authentication provider.
    public class User
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}