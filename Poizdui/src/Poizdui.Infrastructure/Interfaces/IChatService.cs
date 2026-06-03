using Poizdui.Domain;

namespace Poizdui.Infrastructure.Interfaces;

public interface IChatService
{
    Task<ServiceResult<string>> ChatAsync(
        string message,
        IEnumerable<ChatMessage> history,
        CancellationToken cancellationToken = default);
}

public sealed record ChatMessage(string Role, string Content);