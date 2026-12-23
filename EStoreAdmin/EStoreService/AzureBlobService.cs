using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using EStoreModel.ServiceContracts;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace EStoreService
{
    public class AzureBlobService : IAzureBlobService
    {
        private readonly BlobContainerClient _containerClient;

        public AzureBlobService(IConfiguration configuration)
        {
            var connectionstring = configuration["AzureBlobStorage:AzureConnectionString"];
            var containerName = configuration["AzureBlobStorage:ContainerName"];

            _containerClient = new BlobContainerClient(connectionstring, containerName);
            _containerClient.CreateIfNotExists(PublicAccessType.Blob);
        }

        public void DeleteImage(string imageName)
        {
            BlobClient blobClient = _containerClient.GetBlobClient(imageName);
            blobClient.DeleteIfExists();
        }



        public async Task<(string imageUrl, string imageName)> UploadImageAsync(IFormFile file)
        {
            string extension = Path.GetExtension(file.FileName);
            string imageName = $"{Guid.NewGuid()}{extension}";

            BlobClient blobClient = _containerClient.GetBlobClient(imageName);

            var blobHttpHeaders = new BlobHttpHeaders
            {
                ContentType = file.ContentType
            };

            using var stream = file.OpenReadStream();

            await blobClient.UploadAsync(stream, blobHttpHeaders);

            return (blobClient.Uri.ToString(), imageName);
        }
    }
}
