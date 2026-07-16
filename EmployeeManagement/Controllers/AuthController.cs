using EmployeeManagement.DTOs.Auth;
using EmployeeManagement.Interfaces;
using EmployeeManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IJwtService _jwtService;

        public AuthController(IAuthService authService, IJwtService jwtService)
        {
            _authService = authService;
            _jwtService = jwtService;
        }
        //[AllowAnonymous]
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginRequestDto request)
        {
            var response = await _authService.LoginAsync(request);

            if (response == null)
                return Unauthorized();

            return Ok(response);
        }



        //[AllowAnonymous]
        //[HttpPost("Login")]
        //public IActionResult Login(LoginRequestDto request)
        //{
        //    if (request.Username == "admin"
        //        && request.Password == "123456")
        //    {
        //        return Ok(new LoginResponseDto
        //        {
        //            Token = "JWT_TOKEN",
        //            RefreshToken = "REFRESH_TOKEN",
        //            ExpiryDate = DateTime.Now.AddHours(1)
        //        });
        //    }

        //    return Unauthorized("Invalid Username or Password");
        //}
    }
}
