
using AIChatAPI.Models;
using AIChatAPI.Services.Interfaces;
using Microsoft.Extensions.AI;

namespace AIChatAPI.Services;

public class AIService : IAIService
{
    private readonly IChatClient _chatClient;
    private readonly string _systemPrompt;

    public AIService(IChatClient chatClient, IConfiguration configuration)
    {
        _chatClient = chatClient;
        _systemPrompt = configuration["AISettings:SystemPrompt"]
           ?? "You are a helpful History teacher.";
    }

    public async Task<AIChatAPI.Models.ChatResponse> GetResponseAsync(
        ChatRequest request,
        CancellationToken cancellationToken = default)
    {
        var chatMessages = new List<ChatMessage>
        {
             new ChatMessage(ChatRole.System, _systemPrompt),
             new ChatMessage(ChatRole.User, request.Message)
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
