using Microsoft.EntityFrameworkCore;
using OpenAI;
using OpenAI.Chat;
using MyControllerApi.Data;
using MyControllerApi.Models;
using Pgvector;
using Pgvector.EntityFrameworkCore;
namespace MyControllerApi.Services;

public interface IRagService
{
    Task<string> GetAnswerAsync(string userQuestion, int documentId);
}

public class RagService : IRagService
{
    private readonly AppDbContext _dbContext;
    private readonly IOpenAIVectorService _vectorService;
    private readonly OpenAIClient _openAIClient;

    public RagService(AppDbContext dbContext, IOpenAIVectorService vectorService, OpenAIClient openAIClient)
    {
        _dbContext = dbContext;
        _vectorService = vectorService;
        _openAIClient = openAIClient;
    }

    public async Task<string> GetAnswerAsync(string userQuestion, int documentId)
    {
        //Vectorize the user's question (returns Pgvector.Vector)
        Vector questionVector = await _vectorService.TurnStringToVector(userQuestion);

        //Retrieve relevant chunks from Postgres using EF Core + pgvector
        var chunks = await _dbContext.DocumentChunks
            .Where(c => c.Document.Status == DocumentStatus.Completed 
                     && c.DocumentId == documentId 
                     && c.Embedding != null) 
            .OrderBy(c => c.Embedding!.L2Distance(questionVector)) 
            .Take(3)
            .Select(c => c.Content)
            .ToListAsync();
        string context = string.Join("\n---\n", chunks);

        // Generate final answer using OpenAI Chat
        return await GenerateChatResponseAsync(userQuestion, context);
    }



    private async Task<string> GenerateChatResponseAsync(string question, string context)
    {
        ChatClient chatClient = _openAIClient.GetChatClient("gpt-4o-mini");

        string systemPrompt = $"You are a helpful assistant. Use the following context to answer the user's question. If the answer is not in the context, say you don't know.\n\nContext:\n{context}";

        ChatCompletion completion = await chatClient.CompleteChatAsync(
            new SystemChatMessage(systemPrompt),
            new UserChatMessage(question)
        );

        return completion.Content[0].Text;
    }
}