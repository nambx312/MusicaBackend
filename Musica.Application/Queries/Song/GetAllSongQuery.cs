using MediatR;
using Musica.Application.Common;
using Musica.Application.Dtos.SongDto;

namespace Musica.Application.Queries.Song
{
    public class GetAllSongQuery : IRequest<ApiResponse<List<SongDto>>>
    {
    }
}
