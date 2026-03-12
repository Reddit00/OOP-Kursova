using TeamTaskManagementSystem.Domain.Entities;
public class ApiNotificationObserver : ITaskObserver
{
    public void OnTaskAssigned(Task task)
    {
        Console.WriteLine($"API Notification: Task assigned {task.Title}");
    }
    public void OnTaskCompleted(Task task)
    {
        Console.WriteLine($"API Notification: Task completed {task.Title}");
    }
    public void OnStatusChanged(Task task)
    {
        Console.WriteLine($"API Notification: Status changed {task.Status}");
    }
}