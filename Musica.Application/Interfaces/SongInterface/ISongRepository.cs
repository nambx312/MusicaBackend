using Musica.Application.Dtos.SongDto;

namespace Musica.Application.Interfaces.SongInterface
{
    public interface ISongRepository
    {
        Task<IEnumerable<SongDto>> GetAllSongsAsync(CancellationToken ct = default);
        Task<SongDto> GetSongByUser(int id, CancellationToken ct = default);
        Task<List<SongSearchResultDto>> GetSongBySearch(string query, CancellationToken ct = default);
        Task<SongCreateResponseDto> CreateAsync(SongCreateRequestDto song, CancellationToken ct);
    }
}
