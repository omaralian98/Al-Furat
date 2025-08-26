using Al_Furat.Server.Dtos;
using Al_Furat.Server.Dtos.Message;

namespace Al_Furat.Server.Interfaces;

public interface IMessageService
{
    public Task<PagedResultDto<MessageDto>> GetAllAsync(QueryParametersDto? queryParametersDto = null,
        CancellationToken cancellationToken = default);

    public Task<MessageDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    public Task<MessageDto?> SendAsync(SendMessageDto sendMessageDto, CancellationToken cancellationToken = default);
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}