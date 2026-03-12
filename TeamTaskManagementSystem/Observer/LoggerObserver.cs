using TeamTaskManagementSystem.Domain.Entities;
public class LoggerObserver : ITaskObserver
{
    public void OnTaskAssigned(Task task)
    {
        Console.WriteLine($"[LOG] Task assigned: {task.Title}");
    }
    public void OnTaskCompleted(Task task)
    {
        Console.WriteLine($"[LOG] Task completed: {task.Title}");
    }
    public void OnStatusChanged(Task task)
    {
        Console.WriteLine($"[LOG] Status changed: {task.Status}");
    }
}