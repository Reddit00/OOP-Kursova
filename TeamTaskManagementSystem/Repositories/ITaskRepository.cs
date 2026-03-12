using TeamTaskManagementSystem.Domain.Entities;
public interface ITaskRepository
{
    Task Add(Task task);
    Task<Task> GetById(int id);
    Task<List<Task>> GetAll();
}