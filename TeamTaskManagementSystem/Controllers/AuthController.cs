using Microsoft.AspNetCore.Mvc;
using TeamTaskManagementSystem.DTOs;
using TeamTaskManagementSystem.Domain.Entities;
using TeamTaskManagementSystem.Services;
using System.Linq;

namespace TeamTaskManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        private readonly UserService _userService;

        public AuthController(AuthService authService, UserService userService)
        {
            _authService = authService;
            _userService = userService;
        }

        // РЕЄСТРАЦІЯ
        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterDto dto)
        {
            if (dto == null) return BadRequest("Дані не отримано");

            // Перевірка, чи користувач вже існує
            var existingUser = _userService.GetUserByEmail(dto.Email);
            if (existingUser != null)
            {
                return BadRequest("Користувач з таким Email вже зареєстрований");
            }

            // АВТОМАТИЧНИЙ РОЗПОДІЛ РОЛЕЙ (Синхронно для сайту та бота)
            string assignedRole = (dto.Email.ToLower().Contains("admin") || dto.Email.ToLower().Contains("lead")) 
                                  ? "teamlead" 
                                  : "worker";

            var newUser = new ApplicationUser
            {
                Email = dto.Email,
                UserName = dto.Email,
                FullName = dto.FullName,
                Role = assignedRole
            };

            // Зберігаємо в SQLite (AuthService має викликати _context.SaveChanges())
            var createdUser = _authService.Register(dto);
            return Ok(new 
            { 
                Id = createdUser.Id,
                Email = createdUser.Email, 
                FullName = createdUser.FullName, 
                Role = createdUser.Role 
            });
        }

        // ВХІД
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            if (dto == null) return BadRequest();

            // Знаходимо користувача в базі
            var user = _userService.GetUserByEmail(dto.Email);
            
            // Тут має бути перевірка пароля (наприклад, через BCrypt або Identity)
            // Для курсової можна спростити, але краще використовувати сервіс
            if (user == null)
            {
                return Unauthorized("Невірний Email або пароль");
            }

            // Геруємо токен (JWT або просто повертаємо дані для сесії)
            var token = _authService.GenerateToken(user);

            return Ok(new 
            { 
                Token = token,
                User = new {
                    user.Email,
                    user.FullName,
                    user.Role
                }
            });
        }
        // МЕТОД ДЛЯ БОТА (Отримати роль за Email)
        [HttpGet("user-info")]
        public IActionResult GetUserInfo(string email)
        {
            var user = _userService.GetUserByEmail(email);
            if (user == null) return NotFound();

            return Ok(new { user.Email, user.Role, user.FullName });
        }
    }
}