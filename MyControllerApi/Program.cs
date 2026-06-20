using Azure.Storage.Blobs;
using Npgsql.EntityFrameworkCore.PostgreSQL;
using OpenAI;
using System.ClientModel;
using MyControllerApi.Data;
using Microsoft.EntityFrameworkCore;
using MyControllerApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();








# region  Azure Blob Storage setup
//personal note: to get D.I technique, remember reigster it once in Program.cs, then inject it in the constructor of the class where you want to use it.
var azuriteConnString = "UseDevelopmentStorage=true;";
builder.Services.AddSingleton(x => new BlobServiceClient(azuriteConnString));

//register blob storage service
//OR JUST builder.Services.AddScoped<IBlobStorageService, BlobStorageService>()
builder.Services.AddScoped<IBlobStorageService>(op =>
{
    return new BlobStorageService(op.GetRequiredService<BlobServiceClient>());
});
#endregion












# region  OpenAI setup
//personal note: to get D.I technique, remember reigster it once in Program.cs, then inject it in the constructor of the class where you want to use it.

// 1. Register the infrastructure client as a Singleton
builder.Services.AddSingleton(new OpenAIClient(new ApiKeyCredential("your-api-key")));

// 2. Read the model name dynamically from configuration
string configuredModel = builder.Configuration["OpenAI:EmbeddingModel"] ?? "text-embedding-3-small";

// 3. Register your service, pulling OpenAIClient out of the DI container cleanly
builder.Services.AddSingleton<IOpenAIVectorService>(op =>
{
    var openAiClient = op.GetRequiredService<OpenAIClient>();

    return new OpenAIVectorService(openAiClient, configuredModel, "test");
});
#endregion













# region  DbContext and Pgvector setup
var pgConnectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
    throw new InvalidOperationException("Connection string 'DefaultConnection'" + " not found.");

//https://github.com/pgvector/pgvector-dotnet
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(pgConnectionString, o =>
    {
         o.UseVector();
    }
    ));

#endregion







var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
