using Al_Furat.ApiModel.Data;
using Al_Furat.ApiModel.Models;
using Al_Furat.Contracts.Dtos;
using Al_Furat.Contracts.Dtos.Message;
using Al_Furat.Contracts.Interfaces;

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

        return new MessageDto(message.Id, message.MessageContent, message.Name, message.Email, message.IsRead);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}