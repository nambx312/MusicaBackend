using MediatR;
using Musica.Application.Common;
using Musica.Application.Dtos.SongDto;

namespace Musica.Application.Queries.Song
{
    public class GetSongSearchQuery : IRequest<ApiResponse<List<SearchResultDto>>>
    {
        public string Query { get; set; } = null!;
    }
}
