using JwtAuthDemo.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace JwtAuthDemo.Services
{
    public class TokenService
    {
        private readonly string _key;

        public TokenService(IConfiguration config)
        {
            _key = config["Jwt:Key"]
                ??throw new Exception("JWT key is missing in configuration");
        }
       public string GenerateToken (User user)
        {
            var claims = new[]
            {
                new Claim (ClaimTypes.Name , user.Username),
                new Claim (ClaimTypes.Role, user.Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);


            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
                );
                return new JwtSecurityTokenHandler().WriteToken(token);
                
        }
    }
}
