using Musica.Application.Dtos.SongDto;

namespace Musica.Application.Interfaces.SongInterface
{
    public interface ISongRepository
    {
        Task<IEnumerable<SongDto>> GetAllSongsAsync(CancellationToken ct = default);
    }
}
