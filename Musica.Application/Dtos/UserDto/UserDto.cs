using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Musica.Application.Dtos.UserDto
{
    public class UserDto
    {
        public int Id { get; set; }
        public string? Username { get; set; } = string.Empty;
        public string? Password { get; set; }
        public string? Email { get; set; } = string.Empty;
        public bool? IsVerified { get; set; }
        public string? ProfilePicture { get; set; }
        public string? HeaderPicture { get; set; }
        public string? Bio { get; set; }
        public string? Country { get; set; }
        public string? Province { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
