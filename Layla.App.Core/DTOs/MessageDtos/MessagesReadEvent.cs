namespace Layla.App.Core.DTOs.MessageDtos
{
    public record MessagesReadEvent(int ConversationId, int ReaderId, DateTime ReadAt);
}
