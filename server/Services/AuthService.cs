using BudgetTrackerEnterprise.Models;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BudgetTrackerEnterprise.Services
{
    /// <summary>
    /// A very simple authentication service that issues JWT tokens for a
    /// hardcoded set of users. In a production system you would use
    /// ASP.NET Core Identity with a persistent user store.
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly IDictionary<string, string> _users = new Dictionary<string, string>
        {
            { "admin", "password" },
            { "user", "password" }
        };
        private readonly string _secret;

        public AuthService(IConfiguration configuration)
        {
            _secret = configuration.GetValue<string>("JwtSecret") ?? "ReplaceThisSecretInProduction";
        }

        public string? Authenticate(string username, string password)
        {
            if (!_users.ContainsKey(username) || _users[username] != password)
            {
                return null;
            }
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_secret);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, username)
                }),
                Expires = DateTime.UtcNow.AddHours(6),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}