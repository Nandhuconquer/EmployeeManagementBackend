using EmployeeManagement.Data;
using EmployeeManagement.DTOs.Auth;
using EmployeeManagement.Interfaces;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace EmployeeManagement.Services
{
    public class AuthService : IAuthService
    {
        private readonly EmployeeDbContext _context;
        private readonly IJwtService _jwtService;
        public AuthService(EmployeeDbContext context, IJwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }
        public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto request)
        {
            var user = await _context.Users
                .Include(x => x.Role)
                .FirstOrDefaultAsync(x => x.Username == request.Username &&
                    x.IsActive);

            if (user == null)
                return null;

            // Verify password using BCrypt
            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                return null;

            return _jwtService.GenerateToken(user);
        }
       
    }
}
