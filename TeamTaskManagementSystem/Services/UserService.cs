using System.Linq;
using TeamTaskManagementSystem.Domain.Entities;
using TeamTaskManagementSystem.Repositories;

namespace TeamTaskManagementSystem.Services
{
    public class UserService
    {
        private readonly IUserRepository _userRepo;

        public UserService(IUserRepository userRepo)
        {
            _userRepo = userRepo;
        }

        public ApplicationUser GetUserById(int id)
        {
            return _userRepo.GetById(id);
        }

        public ApplicationUser? GetUserByEmail(string email)
        {
            return _userRepo.GetAll().FirstOrDefault(u => u.Email == email);
        }
    }
}