using System;
using DomainTask = TeamTaskManagementSystem.Domain.Entities.Task;
namespace TeamTaskManagementSystem.Observer
{
    public class NotificationObserver : ITaskObserver
    {
        public void OnTaskAssigned(DomainTask task)
        {
            Console.WriteLine($"[Внутрішнє сповіщення] Нова задача: '{task.Title}'");
        }

        public void OnTaskCompleted(DomainTask task)
        {
            Console.WriteLine($"[Внутрішнє сповіщення] Задача закрита: '{task.Title}'");
        }

        public void OnStatusChanged(DomainTask task)
        {
            // Тут могла б бути логіка збереження сповіщення в базу даних для UI
            Console.WriteLine($"[Внутрішнє сповіщення] Оновлення статусу задачі: '{task.Title}'");
        }
    }
}