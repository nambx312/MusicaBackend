using MediatR;
using Musica.Application.Commands.User.Actions;
using Musica.Application.Commands.User.Validators.User;
using Musica.Application.Interfaces.Other;
using Musica.Infrastructure.Persistence.Models;

namespace Musica.Application.Commands.User
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResult>
    {
        private readonly IJwtTokenService _jwtTokenService;
        private readonly UserValidator _userValidator;
        public LoginCommandHandler(IJwtTokenService jwtTokenService, UserValidator userValidator)
        {
            _jwtTokenService = jwtTokenService;
            _userValidator = userValidator;
        }
        public async Task<LoginResult> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var userDto = await _userValidator.ValidateAsync(request.Username, request.Password);
            if (userDto == null)
                throw new Exception("Invalid username or password");
            var token = _jwtTokenService.GenerateToken(userDto.Id.ToString(), userDto.Username);
            return new LoginResult
            {
                Token = token,
                UserId = userDto.Id.ToString(),
                Username = userDto.Username
            };
        }
    }
}
