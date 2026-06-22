using Azure.Storage.Blobs;



namespace MyControllerApi.Services;
public interface IAzureFunctionTest {
    Task ProcessAndIngestPdfAsync(Stream pdfStream, string fileName);
}

public class AzureFunctionTest : IAzureFunctionTest {

    public AzureFunctionTest() {
    }

    
}