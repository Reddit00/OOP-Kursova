using TeamTaskManagementSystem.Data;
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    public ITaskRepository Tasks { get; }
    public IUserRepository Users { get; }
    public UnitOfWork(
        AppDbContext context,
        ITaskRepository tasks,
        IUserRepository users)
    {
        _context = context;
        Tasks = tasks;
        Users = users;
    }
    public async Task Save()
    {
        await _context.SaveChangesAsync();
    }
}