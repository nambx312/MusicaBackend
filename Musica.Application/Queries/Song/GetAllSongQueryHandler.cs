using MediatR;
using Musica.Application.Common;
using Musica.Application.Dtos.SongDto;
using Musica.Application.Interfaces.SongInterface;

namespace Musica.Application.Queries.Song
{
    public class GetAllSongQueryHandler : IRequestHandler<GetAllSongQuery, ApiResponse<List<SongDto>>>
    {
        private readonly ISongRepository _repo;
        public GetAllSongQueryHandler(ISongRepository repo)
        {
            _repo = repo;
        }
        public async Task<ApiResponse<List<SongDto>>> Handle(GetAllSongQuery request, CancellationToken cancellationToken)
        {
            var songs = (await _repo.GetAllSongsAsync()).ToList();
            return new ApiResponse<List<SongDto>>
            { 
                isSuccess = true,
                Data = songs,
                Message = "Songs retrieved successfully"
            };
        }
    }
}
