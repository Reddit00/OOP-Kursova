using Microsoft.EntityFrameworkCore;
using TeamTaskManagementSystem.Domain.Entities;
public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;
    public UserRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<List<ApplicationUser>> GetAll()
    {
        return await _context.Users.ToListAsync();
    }
    public async Task<ApplicationUser> GetById(int id)
    {
        return await _context.Users.FindAsync(id);
    }
    public async Task Add(ApplicationUser user)
    {
        await _context.Users.AddAsync(user);
    }
}