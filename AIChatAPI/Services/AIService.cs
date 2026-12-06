
using AIChatAPI.Models;
using AIChatAPI.Services.Interfaces;
using Microsoft.Extensions.AI;

namespace AIChatAPI.Services;

public class AIService : IAIService
{
    private readonly IChatClient _chatClient;

    public AIService(IChatClient chatClient)
    {
        _chatClient = chatClient;
    }

    public async Task<AIChatAPI.Models.ChatResponse> GetResponseAsync(
        ChatRequest request,
        CancellationToken cancellationToken = default)
    {
        var chatMessages = new List<ChatMessage>
        {
            new ChatMessage(
                ChatRole.User,
                request.Message)
        };

        var response = await _chatClient.GetResponseAsync(
            chatMessages,
            cancellationToken: cancellationToken);

        return new AIChatAPI.Models.ChatResponse
        {
            Answer = response.Text ?? string.Empty
        };
    }
}
