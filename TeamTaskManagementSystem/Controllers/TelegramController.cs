using Microsoft.AspNetCore.Mvc;
using Telegram.Bot;
using Telegram.Bot.Types;
using TeamTaskManagementSystem.Services;
namespace TeamTaskManagementSystem.Controllers;
[ApiController]
[Route("api/telegram")]
public class TelegramController : ControllerBase
{
    private readonly TaskService _service;
    public TelegramController(TaskService service)
    {
        _service = service;
    }
    [HttpPost]
    public async Task<IActionResult> Update([FromBody] Update update)
    {
        if (update.Message.Text.StartsWith("/create"))
        {
            var title = update.Message.Text.Replace("/create ", "");
            await _service.CreateSimpleTask(title);
        }
        return Ok();
    }
}