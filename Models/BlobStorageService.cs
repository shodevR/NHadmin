using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Threading.Tasks;

namespace NHBackendMigration.Services
{
    public class BlobStorageService
    {
        private readonly BlobServiceClient _blobServiceClient;
        private readonly string _blobContainerName;

        public BlobStorageService(IConfiguration configuration)
        {
            // Fetch Azure Storage Connection String correctly
            string connectionString = configuration["AzureStorage:ConnectionString"];
            _blobServiceClient = new BlobServiceClient(connectionString);
            _blobContainerName = configuration["BlobContainerName"];
        }

        public async Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType)
        {
            try
            {
                var containerClient = _blobServiceClient.GetBlobContainerClient(_blobContainerName);

                // Ensure the container exists
                await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

                // Get the BlobClient
                var blobClient = containerClient.GetBlobClient(fileName);

                // Set the blob upload options
                var blobHttpHeaders = new BlobHttpHeaders { ContentType = contentType };

                // Use BlobUploadOptions to specify HTTP headers and other options
                var blobUploadOptions = new BlobUploadOptions { HttpHeaders = blobHttpHeaders };

                // Upload the file to Blob Storage
                await blobClient.UploadAsync(fileStream, blobUploadOptions);
                fileStream.Dispose();
                return blobClient.Uri.ToString();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error uploading file: {ex.Message}");
                return string.Empty;
            }
        }

        public async Task<Stream> DownloadFileAsync(string fileName)
        {
            try
            {
                var containerClient = _blobServiceClient.GetBlobContainerClient(_blobContainerName);
                var blobClient = containerClient.GetBlobClient(fileName);

                var response = await blobClient.DownloadAsync();
                return response.Value.Content;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error downloading file: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> DeleteFileAsync(string fileName)
        {
            try
            {
                var containerClient = _blobServiceClient.GetBlobContainerClient(_blobContainerName);
                var blobClient = containerClient.GetBlobClient(fileName);

                var result = await blobClient.DeleteIfExistsAsync();
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting file: {ex.Message}");
                return false;
            }
        }
    }
}
