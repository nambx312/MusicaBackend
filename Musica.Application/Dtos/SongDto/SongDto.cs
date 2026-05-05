using Microsoft.AspNetCore.Http;

namespace Musica.Application.Dtos.SongDto
{
    public class SongDto
    {
        public int? Id { get; set; }
        public string? Username { get; set; }
        public string? Title { get; set; }
        public string? Artwork { get; set; }
        public string? Path { get; set; }
        public bool? IsPublic { get; set; }
        public string? Bio { get; set; }
        public int? Genre { get; set; }
        public int? Duration { get; set; }
        public int? Likes { get; set; }
    }
    public class SongCreateRequestDto
    {
        public string Title { get; set; } = string.Empty;

        public string? Artwork { get; set; }

        public string Path { get; set; } = string.Empty;

        public bool Privacy { get; set; }

        public string? Bio { get; set; }

        public int Duration { get; set; }

        public int Genre { get; set; }
    }
    public class SongCreateResponseDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Artwork { get; set; } = string.Empty;

        public string Path { get; set; } = string.Empty;

        public bool IsPublic { get; set; }

        public DateTime? CreatedAt { get; set; }

        public SongDetailResponseDto SongDetail { get; set; } = new();

        public List<ArtistResponseDto> Artists { get; set; } = new();
    }
    public class SongDetailResponseDto
    {
        public string? Bio { get; set; }
        public int Duration { get; set; }
        public int Genre { get; set; }
    }
    public class ArtistResponseDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
    }
}
