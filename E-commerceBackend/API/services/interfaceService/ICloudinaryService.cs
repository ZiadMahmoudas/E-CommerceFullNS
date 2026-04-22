
using API.DTOS.CloudinaryImage;

namespace API.services.interfaceService
{
    public interface ICloudinaryService
    {
          Task<CloudinaryUploadResult> UploadImageAsync(IFormFile file, string folder = "products");
        Task<bool> DeleteImageAsync(string publicId);
    }
}