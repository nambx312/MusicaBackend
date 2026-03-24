using MediatR;

namespace Musica.Application.Commands.User.Actions
{
    public class LoginCommand : IRequest<LoginResult>
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class LoginResult
    {
        public string Token { get; set; }
        public string UserId { get; set; }
        public string Username { get; set; }
    }
}
