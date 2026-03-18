using System;
using System.Net.Http;
using DomainTask = TeamTaskManagementSystem.Domain.Entities.Task;

namespace TeamTaskManagementSystem.Observer
{
    public class TelegramNotificationObserver : ITaskObserver
    {
        // Вставте ваші дані сюди
        private readonly string _botToken = "8716433342:AAHoah5Humclg2I9Rwq2TxlmWbR2DaLusvA"; 
        private readonly string _chatId = "565247884"; 
        
        private static readonly HttpClient client = new HttpClient();

        public void OnTaskAssigned(DomainTask task)
        {
            SendMessage($"[TaskFlow] Задачу '{task.Title}' призначено користувачу ID: {task.AssignedToId}");
        }

        public void OnTaskCompleted(DomainTask task)
        {
            SendMessage($"[TaskFlow] Задачу '{task.Title}' виконано.");
        }

        public void OnStatusChanged(DomainTask task)
        {
            SendMessage($"[TaskFlow] Статус задачі '{task.Title}' змінено на {task.Status}");
        }

        private void SendMessage(string message)
        {
            // Перевірка, щоб код не впав
            if (string.IsNullOrEmpty(_chatId) || _chatId == "565247884") return;

            // URL для запиту до Telegram API
            string url = $"https://api.telegram.org/bot8716433342:AAHoah5Humclg2I9Rwq2TxImWbR2DaLusvA/sendMessage?chat_id={_chatId}&text={Uri.EscapeDataString(message)}";
            System.Threading.Tasks.Task.Run(() => client.GetAsync(url));
            
            Console.WriteLine($"[Telegram] Відправлено повідомлення: {message}");
        }
    }
}