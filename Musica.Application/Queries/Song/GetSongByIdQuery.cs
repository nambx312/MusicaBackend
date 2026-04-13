using MediatR;
using Musica.Application.Common;
using Musica.Application.Dtos.SongDto;

namespace Musica.Application.Queries.Song
{
    public class GetSongByIdQuery : IRequest<ApiResponse<SongDto>>
    {
        public int Id { get; set; }
    }
}
