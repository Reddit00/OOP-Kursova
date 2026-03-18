using System.Collections.Generic; // Обов'язково для IEnumerable
using System.Linq;
using TeamTaskManagementSystem.Database;
using TeamTaskManagementSystem.Domain.Entities;

namespace TeamTaskManagementSystem.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public ApplicationUser GetById(int id)
        {
            return _context.Users.FirstOrDefault(u => u.Id == id);
        }

        // --- ТОЙ САМИЙ МЕТОД, ЯКОГО БРАКУВАЛО ---
        public IEnumerable<ApplicationUser> GetAll()
        {
            return _context.Users.ToList();
        }
    }
}