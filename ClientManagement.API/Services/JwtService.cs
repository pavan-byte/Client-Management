using ClientManagement.API.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ClientManagement.API.Services
{
    public class JwtService : IJwtService
    {
        private readonly IConfiguration _configuration;

        public JwtService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateToken(User user)
        {
            var jwtsettings = _configuration.GetSection("JwtSettings");


            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtsettings["SecretKey"]));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };
            var token = new JwtSecurityToken(
            
                issuer : jwtsettings["Issuer"],
                audience: jwtsettings["Audience"],
                claims:claims,
                expires: DateTime.Now.AddMinutes(
                    Convert.ToDouble(jwtsettings["ExpiryMinutes"])
                    ),
                signingCredentials:credentials
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}