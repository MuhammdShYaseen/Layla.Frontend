using Layla.App.Core.DTOs.MessageDtos;

namespace Layla.App.Interfaces.Chat
{
    public interface IMessageService
    {
        Task<MessageDto> SendTextAsync(int conversationId, int senderId, string content, CancellationToken ct);
        Task<MessageDto> SendVoiceAsync(int conversationId, int senderId, Stream file, int duration, CancellationToken ct);
        Task<bool> MarkAsReadAsync(int conversationId, int userId, CancellationToken ct);
    }
}
