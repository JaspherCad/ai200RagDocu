using Azure.Storage.Blobs;



namespace MyControllerApi.Services;
public interface IBlobStorageService {
    Task<string> UploadDocumentAsync(Stream fileStream, string fileName);
}

public class BlobStorageService : IBlobStorageService {
    private readonly BlobServiceClient _blobServiceClient;
    private const string ContainerName = "documents";

    public BlobStorageService(BlobServiceClient blobServiceClient) {
        _blobServiceClient = blobServiceClient;
    }

    public async Task<string> UploadDocumentAsync(Stream fileStream, string fileName) {
        /*
        Get blob container --> get blob client (include file name) --> upload (file stream from multipart form) to blob storage
        */
        var containerClient = _blobServiceClient.GetBlobContainerClient(ContainerName);
        await containerClient.CreateIfNotExistsAsync();

        var blobClient = containerClient.GetBlobClient(fileName);
        await blobClient.UploadAsync(fileStream, overwrite: true);
        
        // THEORETICALLY: azure function listens to the blob storage, when a new file is uploaded
        // it triggers the function, which then processes the file and THEN the chunks and embeddings in the ==> database.
        return blobClient.Uri.ToString();
    }
}