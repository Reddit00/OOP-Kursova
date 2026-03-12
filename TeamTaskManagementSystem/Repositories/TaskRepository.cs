using Microsoft.EntityFrameworkCore;
using TeamTaskManagementSystem.Data;
using TeamTaskManagementSystem.Domain.Entities;
public class TaskRepository : ITaskRepository
{
    private readonly ApplicationDbContext _context;

    public TaskRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task Add(Task task)
    {
        await _context.Tasks.AddAsync(task);
    }
    public async Task<List<Task>> GetAll()
    {
        return await _context.Tasks.ToListAsync();
    }
    public async Task<Task> GetById(int id)
    {
        return await _context.Tasks.FindAsync(id);
    }
}