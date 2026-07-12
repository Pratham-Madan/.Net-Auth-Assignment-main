using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using User_Auth.Models;

namespace User_Auth.Services
{
    public class Auth : IAuth
    {
        private readonly IUserRepository _repository;
        private readonly IConfiguration _configuration;

        public Auth(
            IUserRepository repository,
            IConfiguration configuration)
        {
            _repository = repository;
            _configuration = configuration;
        }

        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var user = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                Username = dto.Username,
                Password = dto.Password
            };

            var result = await _repository.Register(user);

            return new OkObjectResult(result);
        }

        public async Task<IActionResult> SignIn(LoginDto dto)
        {
            var user = await _repository.SignIn(
                dto.Username,
                dto.Password);

            if (user == null)
            {
                return new UnauthorizedObjectResult(
                    "Invalid username or password");
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim("UserId", user.Id.ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: credentials);

            var jwtToken = new JwtSecurityTokenHandler()
                .WriteToken(token);

            return new OkObjectResult(new
            {
                Token = jwtToken
            });
        }

        public IActionResult Profile()
        {
            return new OkObjectResult("You are authorized.");
        }
    }
}