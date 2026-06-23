using OpenAI;
using OpenAI.Audio;
using OpenAI.Embeddings;
using OpenAI.Images;
using Pgvector;

namespace MyControllerApi.Services;


public interface IOpenAIVectorService
{
    Task<Vector> TurnStringToVector(string text);
}

public class OpenAIVectorService : IOpenAIVectorService
{
    private readonly OpenAIClient _openAIClient;
    private readonly EmbeddingClient _embeddingClient;
    private readonly ImageClient _imageClient;
    private readonly AudioClient _audioClient;



    //CALLED ONCE BECAUSE THIS IS A SINGLETON SERVICE, so the constructor is called only once when the application starts.
    public OpenAIVectorService(OpenAIClient openAIClient, IConfiguration configuration)
    {
        _openAIClient = openAIClient;
        //IDEA: get EMBEDDING FIRST: then use openAiEmbedding because it has many method such as openAiVideo, openAiImage, openAiAudio, openAiText, etc. 
        //EmbeddingClient --> GenerateEmbeddingAsync(string text) --> returns OpenAIEmbedding 

        string configuredModel = configuration["OpenAI:EmbeddingModel"] ?? "text-embedding-3-small";
        _embeddingClient = _openAIClient.GetEmbeddingClient(configuredModel);
        _imageClient = _openAIClient.GetImageClient("asd");
        _audioClient = _openAIClient.GetAudioClient("asd");
    }


    public async Task<Vector> TurnStringToVector(string text)
    {
        var result = await _embeddingClient.GenerateEmbeddingAsync(text);


        //safely call ToFloats() and convert it into a Pgvector.Vector
        return new Vector(result.Value.ToFloats().ToArray());
    }
}