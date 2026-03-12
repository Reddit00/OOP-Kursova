using TeamTaskManagementSystem.Domain.Entities;
public interface ITaskObserver
{
    void OnTaskAssigned(Task task);
    void OnTaskCompleted(Task task);
    void OnStatusChanged(Task task);
}