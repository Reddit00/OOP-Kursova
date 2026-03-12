using TeamTaskManagementSystem.Domain.Entities;
public interface IUserRepository
{
    Task<List<ApplicationUser>> GetAll();
    Task<ApplicationUser> GetById(int id);
    Task Add(ApplicationUser user);
}