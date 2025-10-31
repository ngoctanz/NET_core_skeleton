using aspiCore.Dtos.Api;
using aspiCore.Dtos.Auth;
using aspiCore.Services;
using Microsoft.AspNetCore.Mvc;

namespace aspiCore.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<ActionResult> Register([FromBody] RegisterDto registerDto)
        {
            var user = await _authService.RegisterAsync(registerDto);
            if (user == null) return BadRequest(new { message = "Email or Username already exists!" });
            return Ok(new { message = "Register successful" });

        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);
            if (result == null)
                return Unauthorized(new { message = "Invalid username or password" });
            var response = new ApiResponse<Object>(status: 200, message: "Login successful!", data: result);
            return Ok(response);
        }
    }
}
