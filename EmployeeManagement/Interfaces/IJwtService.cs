using EmployeeManagement.Data;
using EmployeeManagement.DTOs.Auth;
namespace EmployeeManagement.Interfaces
{
    public interface IJwtService
    {
        LoginResponseDto GenerateToken(User user);

        string GenerateRefreshToken();
    }
}
