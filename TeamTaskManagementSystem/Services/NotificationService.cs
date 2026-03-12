using TeamTaskManagementSystem.Domain.Entities;
using TeamTaskManagementSystem.Observers;
public class NotificationService
{
    private readonly IEnumerable<ITaskObserver> _observers;
    public NotificationService(IEnumerable<ITaskObserver> observers)
    {
        _observers = observers;
    }
    public void NotifyTaskAssigned(Task task)
    {
        foreach (var observer in _observers)
            observer.OnTaskAssigned(task);
    }
    public void NotifyTaskCompleted(Task task)
    {
        foreach (var observer in _observers)
            observer.OnTaskCompleted(task);
    }
}