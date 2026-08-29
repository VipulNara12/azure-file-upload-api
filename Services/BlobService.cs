using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace FileUploadApi.Services
{
    public class BlobService
    {
        private readonly BlobContainerClient _containerClient;

        public BlobService(IConfiguration configuration)
        {
            var accountName = configuration["AzureStorage:AccountName"];
            var accountKey = configuration["AzureStorage:AccountKey"];
            var containerName = configuration["AzureStorage:ContainerName"];

            if (string.IsNullOrWhiteSpace(accountName))
                throw new Exception("AzureStorage:AccountName is missing.");

            if (string.IsNullOrWhiteSpace(accountKey))
                throw new Exception("AzureStorage:AccountKey is missing.");

            if (string.IsNullOrWhiteSpace(containerName))
                throw new Exception("AzureStorage:ContainerName is missing.");

            var connectionString =
                $"DefaultEndpointsProtocol=https;" +
                $"AccountName={accountName};" +
                $"AccountKey={accountKey};" +
                $"EndpointSuffix=core.windows.net";

            _containerClient = new BlobContainerClient(
                connectionString,
                containerName);
        }

        public async Task<string> UploadFileAsync(IFormFile file)
        {
            var fileName = Guid.NewGuid() + "_" + file.FileName;

            var blobClient = _containerClient.GetBlobClient(fileName);

            using var stream = file.OpenReadStream();

            await blobClient.UploadAsync(stream, overwrite: true);

            return blobClient.Uri.ToString();
        }

        public async Task<List<object>> GetFilesAsync()
        {
            var files = new List<object>();

            await foreach (BlobItem blobItem in _containerClient.GetBlobsAsync())
            {
                var blobClient = _containerClient.GetBlobClient(blobItem.Name);

                BlobProperties properties =
                    await blobClient.GetPropertiesAsync();

                files.Add(new
                {
                    FileName = blobItem.Name,
                    FileSize = properties.ContentLength,
                    ContentType = properties.ContentType,
                    LastModified = properties.LastModified,
                    BlobUrl = blobClient.Uri.ToString()
                });
            }

            return files;
        }

        public async Task<object?> GetFileByNameAsync(string fileName)
        {
            var blobClient = _containerClient.GetBlobClient(fileName);

            if (!await blobClient.ExistsAsync())
            {
                return null;
            }

            BlobProperties properties =
                await blobClient.GetPropertiesAsync();

            return new
            {
                FileName = fileName,
                FileSize = properties.ContentLength,
                ContentType = properties.ContentType,
                LastModified = properties.LastModified,
                BlobUrl = blobClient.Uri.ToString()
            };
        }
    }
}