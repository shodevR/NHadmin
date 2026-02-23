using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Threading.Tasks;

namespace NHBackendAPIMigration.Services
{
    public class ImageUploadService
    {
        private readonly BlobServiceClient _blobServiceClient;
        private readonly BlobContainerClient _containerClient;


        public ImageUploadService(IConfiguration configuration)
        {
            var connectionString = configuration["AzureStorage:ConnectionString"];
            var containerName = "adminpanel"; // Updated key for clarity

            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Azure Storage connection string is not configured properly.");

            if (string.IsNullOrWhiteSpace(containerName))
                throw new ArgumentException("Blob container name is not configured properly.");

            _blobServiceClient = new BlobServiceClient(connectionString);
            _containerClient = _blobServiceClient.GetBlobContainerClient(containerName);

            // Ensure the container exists with public access set to Blob
            _containerClient.CreateIfNotExists(PublicAccessType.Blob);
        }

        public async Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType)
        {
            try
            {
                var blobClient = _containerClient.GetBlobClient(fileName);

                var uploadOptions = new BlobUploadOptions
                {
                    HttpHeaders = new BlobHttpHeaders { ContentType = contentType }
                };

                await blobClient.UploadAsync(fileStream, uploadOptions);
                return blobClient.Uri.ToString();
            }
            catch (Exception ex)
            {
                // Replace with proper logging
                Console.WriteLine($"[Upload Error] {ex.Message}");
                return string.Empty;
            }
        }

        public async Task<Stream> DownloadFileAsync(string fileName)
        {
            try
            {
                var blobClient = _containerClient.GetBlobClient(fileName);

                var response = await blobClient.DownloadAsync();
                return response.Value.Content;
            }
            catch (Exception ex)
            {
                // Replace with proper logging
                Console.WriteLine($"[Download Error] {ex.Message}");
                return null;
            }
        }

        public async Task<bool> DeleteFileAsync(string fileName)
        {
            try
            {
                var blobClient = _containerClient.GetBlobClient(fileName);
                var result = await blobClient.DeleteIfExistsAsync();
                return result.Value;
            }
            catch (Exception ex)
            {
                // Replace with proper logging
                Console.WriteLine($"[Delete Error] {ex.Message}");
                return false;
            }
        }
    }
}
