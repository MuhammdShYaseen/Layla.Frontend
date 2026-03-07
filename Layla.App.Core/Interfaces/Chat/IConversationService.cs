

using Layla.App.Core.DTOs.ConversationDtos;

namespace Layla.App.Interfaces.Chat
{
    public interface IConversationService
    {
        Task<ConversationDto> GetOrCreateAsync(int apartmentId, CancellationToken ct);
        Task<IReadOnlyList<ConversationDto>> GetUserConversationsAsync( CancellationToken ct);

        Task<ConversationDetailsDto?> GetDetailsAsync(int conversationId, CancellationToken ct);

        Task CloseAsync(int conversationId, int ownerId, CancellationToken ct);
        Task OpenAsync(int conversationId, int ownerId, CancellationToken ct);
    }
}
