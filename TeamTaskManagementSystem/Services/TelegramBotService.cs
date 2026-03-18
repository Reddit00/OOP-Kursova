using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups; // ДОДАНО ДЛЯ КНОПОК
using TeamTaskManagementSystem.Services;
using TeamTaskManagementSystem.DTOs;
using System.Linq;

namespace TeamTaskManagementSystem.Services
{
    public class TelegramBotService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ITelegramBotClient _botClient;
        private readonly Dictionary<long, TaskDto> _pendingTasks = new();
        private readonly Dictionary<long, string> _authenticatedUsers = new();

        public TelegramBotService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            _botClient = new TelegramBotClient("8716433342:AAHoah5Humclg2I9Rwq2TxImWbR2DaLusvA");
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var receiverOptions = new ReceiverOptions { AllowedUpdates = Array.Empty<UpdateType>() };
            _botClient.StartReceiving(HandleUpdateAsync, HandlePollingErrorAsync, receiverOptions, stoppingToken);
            Console.WriteLine("TelegramBot запущенний (з кнопками!)");
        }

        // --- МЕТОД СТВОРЕННЯ КНОПОК ЗАЛЕЖНО ВІД РОЛІ ---
        private ReplyKeyboardMarkup GetKeyboardByRole(string role)
        {
            if (role == "teamlead")
            {
                // Адмін бачить дві кнопки
                return new ReplyKeyboardMarkup(new[]
                {
                    new KeyboardButton[] { "📋 Мої задачі", "➕ Створити задачу" }
                }) { ResizeKeyboard = true };
            }
            else
            {
                // Воркер бачить тільки свої задачі
                return new ReplyKeyboardMarkup(new[]
                {
                    new KeyboardButton[] { "📋 Мої задачі" }
                }) { ResizeKeyboard = true };
            }
        }

        private async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken ct)
        {
            if (update.Message is not { Text: { } messageText } message) return;
            long chatId = message.Chat.Id;

            using var scope = _serviceProvider.CreateScope();
            var taskService = scope.ServiceProvider.GetRequiredService<TaskService>();
            var userService = scope.ServiceProvider.GetRequiredService<UserService>();

            // 1. ПЕРЕВІРКА АВТОРИЗАЦІЇ
            if (!_authenticatedUsers.ContainsKey(chatId))
            {
                if (messageText.Contains("@")) {
                    var user = userService.GetUserByEmail(messageText);
                    if (user != null) {
                        _authenticatedUsers[chatId] = user.Email;
                        
                        // Створюємо клавіатуру для цього юзера
                        var keyboard = GetKeyboardByRole(user.Role);
                        
                        await botClient.SendMessage(
                            chatId: chatId, 
                            text: $"Вітаю, {user.FullName}! Ваша роль: {user.Role}. \nОберіть дію в меню нижче:", 
                            replyMarkup: keyboard, // ВІДПРАВЛЯЄМО КНОПКИ ТУТ
                            cancellationToken: ct);
                    } else {
                        await botClient.SendMessage(chatId, "Користувача не знайдено в базі сайту.", cancellationToken: ct);
                    }
                } else {
                    await botClient.SendMessage(
                        chatId: chatId, 
                        text: "Введіть ваш Email для входу (той самий, що і на сайті):", 
                        replyMarkup: new ReplyKeyboardRemove(), // Ховаємо клавіатуру, якщо вона була
                        cancellationToken: ct);
                }
                return;
            }

            var email = _authenticatedUsers[chatId];
            var currentUser = userService.GetUserByEmail(email);

            // 2. ЛОГІКА ДЛЯ TEAMLEAD (Створення задач через кнопку)
            if (currentUser != null && currentUser.Role == "teamlead")
            {
                // Реагуємо на текст із кнопки
                if (messageText == "➕ Створити задачу" || messageText == "/create") {
                    _pendingTasks[chatId] = new TaskDto();
                    await botClient.SendMessage(chatId, "Введіть назву нової задачі (або натисніть 'Мої задачі', щоб скасувати):", cancellationToken: ct);
                    return;
                }

                if (_pendingTasks.ContainsKey(chatId)) {
                    // Якщо під час створення задачі користувач передумав і натиснув іншу кнопку
                    if (messageText == "📋 Мої задачі") {
                        _pendingTasks.Remove(chatId);
                        // Продовжить виконання до блоку виведення задач
                    }
                    else 
                    {
                        var dto = _pendingTasks[chatId];
                        if (string.IsNullOrEmpty(dto.Title)) {
                            dto.Title = messageText;
                            await botClient.SendMessage(chatId, "Тепер введіть опис:", cancellationToken: ct);
                        } else {
                            dto.Description = messageText;
                            dto.Deadline = DateTime.Now.AddDays(2);
                            dto.Priority = 1;
                            dto.TaskType = "Feature"; 
                            
                            taskService.CreateTask(dto); 
                            
                            _pendingTasks.Remove(chatId);
                            await botClient.SendMessage(chatId, "✅ Задача успішно створена! Вона вже на сайті.", cancellationToken: ct);
                        }
                        return;
                    }
                }
            }

            // 3. ЛОГІКА ДЛЯ ВСІХ (Перегляд задач через кнопку)
            if (messageText == "📋 Мої задачі" || messageText == "/tasks")
            {
                var tasks = taskService.GetAll(); 
                
                if (!tasks.Any()) {
                    await botClient.SendMessage(chatId, "Задач поки немає.", cancellationToken: ct);
                    return;
                }

                var text = "📋 Списки задач на дошці:\n\n" + string.Join("\n", tasks.Select(t => $"🔹 {t.Title}\n   {t.Description}"));
                await botClient.SendMessage(chatId, text, cancellationToken: ct);
            }
        }

        private Task HandlePollingErrorAsync(ITelegramBotClient client, Exception ex, CancellationToken ct) 
        { 
            Console.WriteLine("Помилка бота: " + ex.Message);
            return Task.CompletedTask; 
        }
    }
}