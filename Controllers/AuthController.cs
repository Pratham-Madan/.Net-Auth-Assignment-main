using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using User_Auth.Models;
using User_Auth.Services;

namespace User_Auth.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuth _auth;

        public AuthController(IAuth auth)
        {
            _auth = auth;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            return await _auth.Register(dto);
        }

        [HttpPost("signin")]
        public async Task<IActionResult> SignIn(LoginDto dto)
        {
            return await _auth.SignIn(dto);
        }

        [Authorize]
        [HttpGet("profile")]
        public IActionResult Profile()
        {
            return _auth.Profile();
        }
    }
}