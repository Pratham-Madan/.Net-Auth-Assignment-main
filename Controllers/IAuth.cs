using Microsoft.AspNetCore.Mvc;
using User_Auth.Models;

namespace User_Auth.Services
{
    public interface IAuth
    {
        Task<IActionResult> Register(RegisterDto dto);
        Task<IActionResult> SignIn(LoginDto dto);
        IActionResult Profile();
    }
}