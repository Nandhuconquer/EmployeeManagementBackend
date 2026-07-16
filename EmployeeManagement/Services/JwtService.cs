using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using EmployeeManagement.DTOs;
using EmployeeManagement.Interfaces;
using EmployeeManagement.DTOs.Auth;
using EmployeeManagement.Data;
namespace EmployeeManagement.Services
{
    public class JwtService : IJwtService
    {
        private readonly IConfiguration _configuration;

        public JwtService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string GenerateRefreshToken()
        {
            var randomBytes = new byte[64];

            using var rng = RandomNumberGenerator.Create();

            rng.GetBytes(randomBytes);

            return Convert.ToBase64String(randomBytes);
        }

        public LoginResponseDto GenerateToken(User user)
        {
           

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Username),

                new Claim(JwtRegisteredClaimNames.Email, user.Email),

                new Claim(ClaimTypes.Role, user.Role.RoleName),

                new Claim("UserId", user.Id.ToString()),

                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                                issuer: _configuration["Jwt:Issuer"],
                                audience: _configuration["Jwt:Audience"],
                                claims: claims,
                                expires: DateTime.UtcNow.AddMinutes(Convert.ToInt32(_configuration["Jwt:AccessTokenMinutes"])),
                                signingCredentials: credentials);

            var jwt = new JwtSecurityTokenHandler().WriteToken(token);

            return new LoginResponseDto
            {
                Token = jwt,
                RefreshToken = GenerateRefreshToken(),
                ExpiryDate = token.ValidTo
            };
        }
    }
}
