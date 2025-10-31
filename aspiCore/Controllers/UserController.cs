using aspiCore.Dtos.Api;
using aspiCore.Services;
using Microsoft.AspNetCore.Mvc;

namespace aspiCore.Controllers
{
    [ApiController]
    [Route("api/user")]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;
        public UserController(UserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userService.GetAll();
            var response = new ApiResponse<object>(status: 200, message: "Success!", data: users);
            return Ok(response);
        }
        [HttpGet("{email}", Name = "GetUserByEmail")]
        public async Task<IActionResult> GetByEmail(string email)
        {
            var user = await _userService.GetByEmail(email);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpDelete("{email}")]
        public async Task<IActionResult> DeleteUserAsync([FromRoute] string email)
        {
            var deleted = await _userService.DeleteUserAsync(email);
            if (deleted == null) return NotFound();
            return Ok(deleted);
        }
    }
}
