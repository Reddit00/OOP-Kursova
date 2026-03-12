using Telegram.Bot;
using TeamTaskManagementSystem.Domain.Entities;

namespace TeamTaskManagementSystem.Observers;

public class TelegramNotificationObserver : ITaskObserver
{
    private readonly TelegramBotClient _bot;

    private readonly long _chatId = -1001944410868;

    public TelegramNotificationObserver()
    {
        _bot = new TelegramBotClient("bot8769228906:AAFRbQQUNdf2kZ_COpdyGQN39Cnl7Vp9xvc");
    }

    public async void OnTaskAssigned(Task task)
    {
        await _bot.SendTextMessageAsync(
            _chatId,
            $"Завдаяння додано\n\n{task.Title}"
        );
    }

    public async void OnTaskCompleted(Task task)
    {
        await _bot.SendTextMessageAsync(
            _chatId,
            $"Завдання виконано\n\n{task.Title}"
        );
    }

    public async void OnStatusChanged(Task task)
    {
        await _bot.SendTextMessageAsync(
            _chatId,
            $"Статус в обробці\n\n{task.Title}\n{task.Status}"
        );
    }
}