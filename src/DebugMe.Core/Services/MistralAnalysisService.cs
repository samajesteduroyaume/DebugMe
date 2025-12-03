using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DebugMe.Core.Interfaces;
using Microsoft.Extensions.Configuration;
using OpenAI.Chat;
using OpenAI;

namespace DebugMe.Core.Services;

public class MistralAnalysisService : IAiAnalysisService
{
    private readonly ChatClient _chatClient;

    public MistralAnalysisService(IConfiguration configuration)
    {
        var apiKey = configuration["Mistral:ApiKey"];
        var model = configuration["Mistral:Model"] ?? "mistral-small-latest";
        
        if (string.IsNullOrEmpty(apiKey))
        {
            throw new InvalidOperationException("Mistral API key is not configured");
        }

        // Mistral API is compatible with OpenAI SDK
        var options = new OpenAIClientOptions 
        { 
            Endpoint = new Uri("https://api.mistral.ai/v1") 
        };
        
        _chatClient = new ChatClient(model, new System.ClientModel.ApiKeyCredential(apiKey), options);
    }

    public async Task<string> ExplainCodeAsync(string code)
    {
        try
        {
            var messages = new List<ChatMessage>
            {
                new SystemChatMessage("You are a helpful code analysis assistant. Explain the provided C# code in a clear and concise manner."),
                new UserChatMessage($"Explain this C# code:\n\n{code}")
            };

            var response = await _chatClient.CompleteChatAsync(messages);
            return response.Value.Content[0].Text;
        }
        catch (Exception)
        {
            return "AI explanation unavailable. Please check your Mistral configuration.";
        }
    }

    public async Task<List<string>> SuggestImprovementsAsync(string code, List<string> diagnostics)
    {
        try
        {
            var diagnosticsText = diagnostics.Any() 
                ? string.Join("\n", diagnostics) 
                : "No errors detected";

            var messages = new List<ChatMessage>
            {
                new SystemChatMessage("You are a helpful code review assistant. Provide 3-5 specific, actionable suggestions to improve the code. Focus on best practices, performance, and readability."),
                new UserChatMessage($"Code:\n{code}\n\nDiagnostics:\n{diagnosticsText}\n\nProvide improvement suggestions:")
            };

            var response = await _chatClient.CompleteChatAsync(messages);
            var suggestions = response.Value.Content[0].Text
                .Split('\n')
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Take(5)
                .ToList();

            return suggestions.Any() ? suggestions : new List<string> { "No specific suggestions at this time." };
        }
        catch (Exception)
        {
            return new List<string> { "AI suggestions unavailable. Please check your Mistral configuration." };
        }
    }
}
