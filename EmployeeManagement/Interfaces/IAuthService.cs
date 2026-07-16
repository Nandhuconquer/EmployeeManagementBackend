using EmployeeManagement.DTOs.Auth;
namespace EmployeeManagement.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto?> LoginAsync(LoginRequestDto request);
    }
}
