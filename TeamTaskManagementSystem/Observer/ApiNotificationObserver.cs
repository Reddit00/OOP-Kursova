using System;
using DomainTask = TeamTaskManagementSystem.Domain.Entities.Task;
namespace TeamTaskManagementSystem.Observer
{
    public class ApiNotificationObserver : ITaskObserver
    {
        public void OnTaskAssigned(DomainTask task) => SendApiWebhook(task, "Assigned");
        public void OnTaskCompleted(DomainTask task) => SendApiWebhook(task, "Completed");
        public void OnStatusChanged(DomainTask task) => SendApiWebhook(task, "StatusChanged");

        private void SendApiWebhook(DomainTask task, string eventName)
        {
            // Імітація відправки HTTP запиту (Webhook) до іншої системи
            Console.WriteLine($"[API Webhook] Відправка події '{eventName}' для задачі ID: {task.Id}");
        }
    }
}