using Microsoft.EntityFrameworkCore;
using Musica.Application.Dtos.SongDto;
using Musica.Application.Interfaces.SongInterface;
using Musica.Application.Interfaces.UserInterface;
using Musica.Infrastructure.Persistence.Models;

namespace Musica.Infrastructure.Repositories
{
    public class SongRepository : ISongRepository
    {
        private readonly MusicaDbContext _context;
        private readonly ICurrentUserService _currentUser;
        public SongRepository(MusicaDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<SongCreateResponseDto> CreateAsync(SongCreateRequestDto song, CancellationToken ct)
        {
            var newSong = new Song
            {
                Title = song.Title,
                Artwork = song.Artwork,
                Path = song.Path,
                IsPublic = song.Privacy,
                UploaderId = int.Parse(_currentUser.UserId),
                CreatedAt = DateTime.UtcNow,
                SongsDetails = new List<SongsDetail>
                {
                    new SongsDetail
                    {
                        Bio = song.Bio,
                        Duration = song.Duration,
                        Genre = song.Genre,
                        Likes = 0,
                        Plays = 0
                    }
                },
                SongArtists = new List<SongArtist>
                {
                    new SongArtist
                    {
                        ArtistId = int.Parse(_currentUser.UserId),
                    }
                }
            };

            await _context.Songs.AddAsync(newSong, ct);
            await _context.SaveChangesAsync(ct);

            return new SongCreateResponseDto
            {
                Id = newSong.Id,
                Title = newSong.Title,
                Artwork = newSong.Artwork ?? string.Empty,
                Path = newSong.Path,
                IsPublic = newSong.IsPublic ?? false,
                CreatedAt = newSong.CreatedAt,
                SongDetail = new SongDetailResponseDto
                {
                    Bio = song.Bio,
                    Duration = song.Duration,
                    Genre = song.Genre
                },
                Artists = new List<ArtistResponseDto>
                {
                    new ArtistResponseDto
                    {
                        Id = int.Parse(_currentUser.UserId),
                    }
                }
            };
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
