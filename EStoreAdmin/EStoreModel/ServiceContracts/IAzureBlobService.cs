using Microsoft.AspNetCore.Http;

namespace EStoreModel.ServiceContracts
{
    public interface IAzureBlobService
    {
        Task<(string imageUrl,string imageName)>UploadImageAsync(IFormFile file);
        void DeleteImage(string imageName);
        
    }
}
