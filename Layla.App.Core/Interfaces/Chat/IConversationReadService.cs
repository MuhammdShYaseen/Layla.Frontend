namespace Layla.App.Interfaces.Chat
{
    public interface IConversationReadService
    {
        Task<bool> IsParticipantAsync(int conversationId, int userId);
        Task<List<int>> GetUserConversationIdsAsync(int userId);
    }
}
