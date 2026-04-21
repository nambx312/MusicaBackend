namespace Musica.Domain.Entities
{
    public class Song
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Artwork { get; set; }

        public int UploaderId { get; set; }

        public bool IsPublic { get; set; } = true;

        public string Path { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public Song(int id, string title, string? artwork, int uploaderId, bool isPublic, string path)
        {
            Id = id;
            Title = title;
            Artwork = artwork;
            UploaderId = uploaderId;
            IsPublic = isPublic;
            Path = path;
        }
    }
}
