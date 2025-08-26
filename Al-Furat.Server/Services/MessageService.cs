using Al_Furat.Server.Data;
using Al_Furat.Server.Dtos;
using Al_Furat.Server.Dtos.Message;
using Al_Furat.Server.Interfaces;
using Al_Furat.Server.Models;

namespace Al_Furat.Server.Services;

public class MessageService(ApplicationDbContext context) : IMessageService
{
    public async Task<PagedResultDto<MessageDto>> GetAllAsync(QueryParametersDto? queryParametersDto = null, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<MessageDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<MessageDto?> SendAsync(SendMessageDto sendMessageDto, CancellationToken cancellationToken = default)
    {
        var message = new Message()
        {
            Name = sendMessageDto.Name,
            Email = sendMessageDto.Email,
            MessageContent = sendMessageDto.MessageContent
        };

        await context.Messages.AddAsync(message, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return MessageDto.Convert(message);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}