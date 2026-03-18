using System;
using DomainTask = TeamTaskManagementSystem.Domain.Entities.Task;
namespace TeamTaskManagementSystem.Observer
{
    public class LoggerObserver : ITaskObserver
    {
        public void OnTaskAssigned(DomainTask task)
        {
            Console.WriteLine($"[LOG - {DateTime.Now}] User {task.AssignedToId} assigned to Task {task.Id}");
        }

        public void OnTaskCompleted(DomainTask task)
        {
            Console.WriteLine($"[LOG - {DateTime.Now}] Task {task.Id} marked as completed");
        }

        public void OnStatusChanged(DomainTask task)
        {
            Console.WriteLine($"[LOG - {DateTime.Now}] Task {task.Id} status changed to {task.Status}");
        }
    }
}