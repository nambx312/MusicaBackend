using MediatR;
using Musica.Application.Commands.User.Actions;
using Musica.Application.Commands.User.Validators.User;
using Musica.Application.Interfaces.Other;
using Musica.Application.Interfaces.UserInterface;

namespace Musica.Application.Commands.User
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResult>
    {
        private readonly IJwtTokenService _jwtTokenService;
        private readonly UserValidator _userValidator;
        private readonly IUserRepository _repo;
        public LoginCommandHandler(IJwtTokenService jwtTokenService, UserValidator userValidator, IUserRepository repo)
        {
            _jwtTokenService = jwtTokenService;
            _userValidator = userValidator;
            _repo = repo;
        }
        public async Task<LoginResult> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _repo.GetByUsernameAsync(request.Username);

            if (user == null)
                throw new Exception("User not found");

            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
                throw new Exception("Wrong password");

            var token = _jwtTokenService.GenerateToken(user.Id.ToString(), user.Username);
            return new LoginResult
            {
                Token = token,
                UserId = user.Id.ToString(),
                Username = user.Username
            };
        }
    }
}
