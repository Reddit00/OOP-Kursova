using System.Linq;
using TeamTaskManagementSystem.Database;
using TeamTaskManagementSystem.Domain.Entities;
using TeamTaskManagementSystem.DTOs;

namespace TeamTaskManagementSystem.Services
{
    public class AuthService
    {
        private readonly ApplicationDbContext _context;

        public AuthService(ApplicationDbContext context)
        {
            _context = context;
        }

        public ApplicationUser Register(RegisterDto dto)
        {
            var user = new ApplicationUser
            {
                UserName = dto.UserName,
                Email = dto.Email,
                FullName = dto.FullName,
                Role = "Developer" // Роль за замовчуванням
            };
            
            _context.Users.Add(user);
            _context.SaveChanges();
            return user;
        }

        public ApplicationUser Login(LoginDto dto)
        {
            // Шукаємо користувача за Email, як того очікує ваш контролер
            return _context.Users.FirstOrDefault(u => u.Email == dto.Email);
        }

        public string GenerateToken(ApplicationUser user)
        {
            // Заглушка для JWT токена
            return "secret-jwt-token-12345";
        }
    }
}