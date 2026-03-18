using System;
namespace TeamTaskManagementSystem.Services
{
    public class NotificationService
    {
        // Цей сервіс можна використовувати для ручного відправлення сповіщень,
        // наприклад, масової розсилки системних повідомлень адміністратором.
        public void SendCustomNotification(string message)
        {
            Console.WriteLine($"[Custom System Notification] {message}");
        }
    }
}