using Microsoft.AspNetCore.Http;

namespace Musica.Application.Interfaces.Other
{
    public interface ICloudinaryService
    {
        Task<string> UploadAudioAsync(IFormFile file, CancellationToken ct = default);
        Task<string> UploadImageAsync(IFormFile file, CancellationToken ct = default);
    }
}
