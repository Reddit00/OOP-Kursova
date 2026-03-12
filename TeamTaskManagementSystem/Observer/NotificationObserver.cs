using TeamTaskManagementSystem.Domain.Entities;
public class NotificationObserver : ITaskObserver
{
    public void OnTaskAssigned(Task task)
    {
        Console.WriteLine($"Notification sent for new task: {task.Title}");
    }
    public void OnTaskCompleted(Task task)
    {
        Console.WriteLine($"Notification sent for completed task: {task.Title}");
    }
    public void OnStatusChanged(Task task)
    {
        Console.WriteLine($"Task status changed: {task.Status}");
    }
}