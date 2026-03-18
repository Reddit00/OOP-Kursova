using DomainTask = TeamTaskManagementSystem.Domain.Entities.Task;
namespace TeamTaskManagementSystem.Observer
{
    public interface ITaskObserver
    {
        void OnTaskAssigned(DomainTask task);
        void OnTaskCompleted(DomainTask task);
        void OnStatusChanged(DomainTask task);
    }
}