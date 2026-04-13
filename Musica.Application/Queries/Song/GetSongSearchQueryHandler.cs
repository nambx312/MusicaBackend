using MediatR;
using Musica.Application.Common;
using Musica.Application.Dtos.SongDto;
using Musica.Application.Interfaces.SongInterface;
using Musica.Application.Interfaces.UserInterface;

namespace Musica.Application.Queries.Song
{
    public class GetSongSearchQueryHandler : IRequestHandler<GetSongSearchQuery, ApiResponse<List<SearchResultDto>>>
    {
        private readonly ISongRepository _songRepo;
        private readonly IUserRepository _userRepo;
        public GetSongSearchQueryHandler(ISongRepository songRepo, IUserRepository userRepo)
        {
            _songRepo = songRepo;
            _userRepo = userRepo;
        }
        public async Task<ApiResponse<List<SearchResultDto>>> Handle(GetSongSearchQuery request, CancellationToken cancellationToken)
        {
            var songRes = await _songRepo.GetSongBySearch(request.Query, cancellationToken);
            var userRes = await _userRepo.GetUserBySearch(request.Query, cancellationToken);

            var res = new SearchResultDto
            {
                Artists = userRes,
                Songs = songRes
            };
            return new ApiResponse<List<SearchResultDto>>(
                true,
                "Search results retrieved successfully",
                new List<SearchResultDto> { res }
            );
        }
    }
}
