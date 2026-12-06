using AIChatAPI.Models;

namespace AIChatAPI.Services.Interfaces
{
    public interface IAIService
    {
        Task<ChatResponse> GetResponseAsync(
        ChatRequest request,
        CancellationToken cancellationToken = default);
    }
}
