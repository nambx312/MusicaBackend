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

        public async Task<List<SongSearchResultDto>> GetSongBySearch(string query, CancellationToken ct = default)
        {
            return await _context.Songs
                .Where(s => s.IsPublic == true &&
                    (
                        EF.Functions.Like(s.Title, $"%{query}%") ||
                        s.SongArtists.Any(sa =>
                            EF.Functions.Like(sa.Artist.Username, $"%{query}%")
                        )
                    )
                )
                .Select(s => new SongSearchResultDto
                {
                    Id = s.Id,
                    Title = s.Title,
                    Artwork = s.Artwork,
                    Username = s.SongArtists
                        .Select(sa => sa.Artist.Username)
                        .FirstOrDefault() ?? "",

                    Plays = s.SongsDetails.Select(s => s.Plays).FirstOrDefault() ?? 0
                })
                .ToListAsync(ct);
        }

        public async Task<SongDto> GetSongByUser(int id, CancellationToken ct = default)
        {
            var songs = await _context.Songs.Where(s => s.Id == id).Select(s => new SongDto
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
            }).FirstOrDefaultAsync(ct);
            return songs;
        }
    }
}
