using Azure.Storage.Blobs;
using Microsoft.Extensions.Configuration;

public class BlobService : IBlobService
{
    private readonly string _connectionString;

    public BlobService(IConfiguration configuration)
    {
        _connectionString = configuration["CONNECTION_STRING"];
    }

    public async Task<string> UploadFileAsync(IFormFile file, string containerName)
    {
        var container = new BlobContainerClient(_connectionString, containerName);
        await container.CreateIfNotExistsAsync();
        var blob = container.GetBlobClient(file.FileName);
        using (var stream = file.OpenReadStream())
        {
            await blob.UploadAsync(stream, overwrite: true);
        }
        return blob.Uri.ToString();
    }
}