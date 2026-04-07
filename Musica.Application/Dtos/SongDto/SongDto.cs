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
}
