using System.Collections.Generic;
using TeamTaskManagementSystem.Domain.Entities;

namespace TeamTaskManagementSystem.Repositories
{
    public interface IUserRepository
    {
        // Твої старі методи (наприклад, GetById, Add тощо)
        ApplicationUser GetById(int id);
        
        // НАШ НОВИЙ МЕТОД має бути ТУТ, всередині інтерфейсу:
        IEnumerable<ApplicationUser> GetAll();
    }
}