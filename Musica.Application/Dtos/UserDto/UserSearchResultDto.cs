namespace Musica.Application.Dtos.UserDto
{
    public class UserSearchResultDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string? ProfilePicture { get; set; }
        public bool IsVerified { get; set; }
    }
}
