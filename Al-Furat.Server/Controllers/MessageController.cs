using Al_Furat.Server.Dtos.Message;
using Al_Furat.Server.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Al_Furat.Server.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class MessageController(IMessageService messageService) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult<MessageDto>> SendMessage(SendMessageDto sendMessageDto,
        CancellationToken cancellationToken = default)
    {
        await messageService.SendAsync(sendMessageDto, cancellationToken);
        return Created();
    }
}
