using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Musica.Application.Dtos.User
{
    public class LoginDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
    }
}
