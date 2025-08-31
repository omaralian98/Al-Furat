namespace Al_Furat.Contracts.Dtos.Message;

public record SendMessageDto(
    string MessageContent,
    string? Name,
    string? Email
);
