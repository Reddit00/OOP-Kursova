using Xunit;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace TeamTaskManagementSystem.Tests
{
    public class TelegramBotTest
    {
        // 1. Тест ініціалізації клієнта
        [Fact]
        public void TelegramBot_Client_IsNotNull_WhenInitialized()
        {
            var botClient = new TelegramBotClient("12345:ABCDEF");
            Assert.NotNull(botClient);
        }

        // 2. Тест роботи з користувачем Телеграму (User API) - ВИПРАВЛЕНО
        [Fact]
        public void TelegramApi_User_Properties_SetCorrectly()
        {
            var user = new User { Id = 12345, Username = "test_user" };
            Assert.Equal(12345, user.Id);
            Assert.Equal("test_user", user.Username);
        }

        // 3. Тест парсингу тексту повідомлення (Message API)
        [Fact]
        public void TelegramApi_Message_ParsesTextCorrectly()
        {
            var message = new Message { Text = "/start" };
            Assert.Equal("/start", message.Text);
        }

        // 4. Тест обробки ідентифікатора чату (Chat API)
        [Fact]
        public void TelegramApi_Message_CanHoldChatId()
        {
            var chat = new Chat { Id = 123456789 };
            var message = new Message { Chat = chat };
            
            Assert.NotNull(message.Chat);
            Assert.Equal(123456789, message.Chat.Id);
        }

        // 5. Тест на безпечність відсутності повідомлення (Null Safety)
        [Fact]
        public void TelegramApi_Update_WithoutMessage_SafelyHandlesNull()
        {
            var update = new Update(); // Пустий запит від сервера Телеграму
            Assert.Null(update.Message);
        }
    }
}