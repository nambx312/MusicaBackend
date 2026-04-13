using MediatR;
using Musica.Application.Common;
using Musica.Application.Dtos.SongDto;
using Musica.Application.Interfaces.SongInterface;

namespace Musica.Application.Queries.Song
{
    public class GetSongByIdQueryHandler
        : IRequestHandler<GetSongByIdQuery, ApiResponse<SongDto>>
    {
        private readonly ISongRepository _repo;
        public GetSongByIdQueryHandler(ISongRepository repo)
        {
            _repo = repo;
        }

        public async Task<ApiResponse<SongDto>> Handle(GetSongByIdQuery request, CancellationToken cancellationToken)
        {

            var song = await _repo.GetSongByUser(request.Id);
            return new ApiResponse<SongDto>
            (
                true,
                "Song retrieved successfully",
                song
            );
        }
    }
}
