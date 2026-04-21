using MediatR;
using Microsoft.EntityFrameworkCore;
using Musica.Application.Commands.Song.Actions;
using Musica.Application.Common;
using Musica.Application.Dtos.SongDto;
using Musica.Application.Interfaces.Other;
using Musica.Application.Interfaces.SongInterface;

namespace Musica.Application.Commands.Song
{
    public class UploadSongCommandHandler : IRequestHandler<UploadSongCommand, ApiResponse<SongCreateResponseDto>>
    {
        private readonly ICloudinaryService _cloud;
        private readonly ISongRepository _repo;
        public UploadSongCommandHandler(ICloudinaryService cloud, ISongRepository repo)
        {
            _cloud = cloud;
            _repo = repo;
        }

        public async Task<ApiResponse<SongCreateResponseDto>> Handle(UploadSongCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var url = _cloud.UploadAudioAsync(request.Audio, cancellationToken).Result;
                var artworkUrl = request.Artwork != null ? _cloud.UploadImageAsync(request.Artwork, cancellationToken).Result : null;

                var newSong = await _repo.CreateAsync(new SongCreateRequestDto
                {
                    Title = request.Title,
                    Bio = request.Bio,
                    Genre = request.Genre,
                    Privacy = request.IsPublic,
                    Path = url,
                    Artwork = artworkUrl
                }, cancellationToken);

                return new ApiResponse<SongCreateResponseDto>(
                     isSuccess: true,
                     Message: "Song uploaded successfully.",
                     Data: new SongCreateResponseDto
                     {
                         Id = newSong.Id,
                         Title = newSong.Title,
                         Artwork = newSong.Artwork,
                         Path = newSong.Path,
                         SongDetail = new SongDetailResponseDto
                         {
                             Bio = newSong.SongDetail.Bio,
                             Duration = newSong.SongDetail.Duration,
                             Genre = newSong.SongDetail.Genre
                         }
                     }
                 );
            }
            catch (DbUpdateException ex)
            {
                return new ApiResponse<SongCreateResponseDto>(
                    false,
                    "Database error",
                    Errors: new[] { ex.Message }
                );
            }
            catch (IOException ex)
            {
                return new ApiResponse<SongCreateResponseDto>(
                    false,
                    "File upload failed",
                    Errors: new[] { ex.Message }
                );
            }
            catch (Exception ex)
            {
                return new ApiResponse<SongCreateResponseDto>(
                    false,
                    "Unexpected error",
                    Errors: new[] { ex.Message }
                );
            }
        }
    }
}
