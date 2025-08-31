namespace Al_Furat.Contracts.Dtos.Message;

public record MessageDto(
    int Id,
    string MessageContent,
    string? Name,
    string? Email,
    bool IsRead
)
{
    // public static MessageDto Convert(ApiModel.Models.Message message)
    // {
    //     return new MessageDto(message.Id, message.MessageContent, message.Name, message.Email, message.IsRead);
    // }
}