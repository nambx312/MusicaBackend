using Microsoft.EntityFrameworkCore;
using Musica.Application.Dtos.SongDto;
using Musica.Application.Interfaces.SongInterface;
using Musica.Infrastructure.Persistence.Models;

namespace Musica.Infrastructure.Repositories
{
    public class SongRepository : ISongRepository
    {
        private readonly MusicaDbContext _context;
        public SongRepository(MusicaDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<SongDto>> GetAllSongsAsync(CancellationToken ct = default)
        {
            var songs = await _context.Songs.Select(s => new SongDto
            {
                Id = s.Id,
                Title = s.Title,
                Artwork = s.Artwork,
                IsPublic = s.IsPublic,
                Username = s.SongArtists.Select(sa => sa.Artist.Username).FirstOrDefault() ?? string.Empty,
                Duration = s.SongsDetails
                .Select(sd => (int?)sd.Duration)
                .FirstOrDefault() ?? 0,
                Bio = s.SongsDetails.Select(sd => sd.Bio).FirstOrDefault() ?? string.Empty,
                Genre = s.SongsDetails.Select(sd => sd.Genre).FirstOrDefault() ?? 0,
                Path = s.Path,
                Likes = s.SongsDetails.Select(sd => sd.Likes).FirstOrDefault() ?? 0,
            }).ToListAsync(ct);

            return songs;
        }
    }
}
