using Musica.Application.Dtos.UserDto;

namespace Musica.Application.Dtos.SongDto
{
    public class SearchResultDto
    {
        public List<SongSearchResultDto> Songs { get; set; }
        public List<UserSearchResultDto> Artists { get; set; }
    }
    public class SongSearchResultDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Artwork { get; set; }

        public string Username { get; set; }
        public string? ProfilePicture { get; set; }

        public int Plays { get; set; }
    }
}
