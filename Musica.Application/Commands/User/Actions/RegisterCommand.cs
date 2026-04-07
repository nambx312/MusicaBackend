using MediatR;
using Musica.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Musica.Application.Commands.User.Actions
{
    public class RegisterCommand : IRequest<ApiResponse<RegisterResult>>
    {
            public string Username { get; set; } 
            public string Email { get; set; } 
            public string Password { get; set; } 
            public string ConfirmPassword { get; set; } 
    }
    public class RegisterResult
    {
        public string Message { get; set; } = "User registered successfully";
    }
}
