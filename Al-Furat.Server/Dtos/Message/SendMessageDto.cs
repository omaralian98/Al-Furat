namespace Al_Furat.Server.Dtos.Message;

public record SendMessageDto(
    string MessageContent,
    string? Name,
    string? Email
);
