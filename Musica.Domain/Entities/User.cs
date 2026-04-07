namespace Musica.Domain.Entities
{
    public class User
    {
        public int? Id { get; private set; }

        public string? Username { get; private set; }
        public string? Email { get; private set; }
        public string Password { get; private set; }

        public string? ProfilePicture { get; private set; }
        public string? HeaderPicture { get; private set; }
        public string? Bio { get; private set; }
                                                                        
        public bool? IsVerified { get; private set; }

        public string? Country { get; private set; }
        public string? Province { get; private set; }

        public DateTime? CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        public User(int? id, string? username, string? email, string? password, bool? isVerified)
        {
            Id = id;
            Username = username;
            Email = email;
            Password = password;
            CreatedAt = DateTime.UtcNow;
            IsVerified = isVerified;
        }
    }
}

