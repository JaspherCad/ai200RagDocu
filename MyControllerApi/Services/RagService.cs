using Microsoft.EntityFrameworkCore;
using OpenAI;
using OpenAI.Chat;
using MyControllerApi.Data;
using MyControllerApi.Models;
using Pgvector;
using Pgvector.EntityFrameworkCore;
namespace MyControllerApi.Services;

public interface IRagService {
    Task<string> GetAnswerAsync(string userQuestion);
}

public class RagService : IRagService {
    private readonly AppDbContext _dbContext;
    private readonly IOpenAIVectorService _vectorService;
    private readonly OpenAIClient _openAIClient;

    public RagService(AppDbContext dbContext, IOpenAIVectorService vectorService, OpenAIClient openAIClient) {
        _dbContext = dbContext;
        _vectorService = vectorService;
        _openAIClient = openAIClient;
    }

    public async Task<string> GetAnswerAsync(string userQuestion) {
        // 1. Vectorize the user's question (returns Pgvector.Vector)
        Vector questionVector = await _vectorService.TurnStringToVector(userQuestion);

        // 2. Retrieve relevant chunks from Postgres using EF Core + pgvector
        string context = await RetrieveContextAsync(questionVector);

        // 3. Generate final answer using OpenAI Chat
        return await GenerateChatResponseAsync(userQuestion, context);
    }

    private async Task<string> RetrieveContextAsync(Vector vector) {
        // L2Distance() is provided by Pgvector.EntityFrameworkCore!
        // It calculates the Euclidean distance and orders by the closest matches.
        var chunks = await _dbContext.DocumentChunks
            .OrderBy(c => c.Embedding.L2Distance(vector))
            .Take(3)
            .Select(c => c.Content)
            .ToListAsync();

        return string.Join("\n---\n", chunks);
    }

    private async Task<string> GenerateChatResponseAsync(string question, string context) {
        ChatClient chatClient = _openAIClient.GetChatClient("gpt-4o-mini"); 

        string systemPrompt = $"You are a helpful assistant. Use the following context to answer the user's question. If the answer is not in the context, say you don't know.\n\nContext:\n{context}";

        ChatCompletion completion = await chatClient.CompleteChatAsync(
            new SystemChatMessage(systemPrompt),
            new UserChatMessage(question)
        );

        return completion.Content[0].Text;
    }
}