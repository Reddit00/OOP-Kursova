using TeamTaskManagementSystem.Domain.Entities;
public class UserService
{
    private readonly IUserRepository _users;
    public UserService(IUserRepository users)
    {
        _users = users;
    }
    public async Task<List<ApplicationUser>> GetUsers()
    {
        return await _users.GetAll();
    }
    public async Task AddUser(ApplicationUser user)
    {
        await _users.Add(user);
    }
}