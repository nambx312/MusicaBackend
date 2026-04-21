using MediatR;
using Microsoft.AspNetCore.Http;
using Musica.Application.Common;
using Musica.Application.Dtos.SongDto;

namespace Musica.Application.Commands.Song.Actions
{
    public class UploadSongCommand : IRequest<ApiResponse<SongCreateResponseDto>>
    {
        public string Title { get; set; } = null!;
        public string? Bio { get; set; }
        public int Genre { get; set; }
        public bool IsPublic { get; set; }

        public IFormFile Audio { get; set; } = null!;
        public IFormFile? Artwork { get; set; }
    }
}
