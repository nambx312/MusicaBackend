using MediatR;
using Musica.Application.Commands.User.Actions;
using Musica.Application.Commands.User.Validators.User;
using Musica.Application.Common;
using Musica.Application.Interfaces.UserInterface;

namespace Musica.Application.Commands.User
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, ApiResponse<RegisterResult>>
    {
        private readonly UserValidator _userValidator;
        private readonly IUserRepository _repo;
        public RegisterCommandHandler(UserValidator userValidator, IUserRepository repo) {
            _userValidator = userValidator;
            _repo = repo;
        }

        async Task<ApiResponse<RegisterResult>> IRequestHandler<RegisterCommand, ApiResponse<RegisterResult>>.Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var validationResult = _userValidator.ValidateUsername(request.Username);
            if (!validationResult)
            {
                throw new Exception("Username is not valid");
            }
            await _repo.AddAsync(new Musica.Domain.Entities.User(0, request.Username, request.Email, BCrypt.Net.BCrypt.HashPassword(request.Password), false));

            return new ApiResponse<RegisterResult>
            {
                isSuccess = true,
                Data = new RegisterResult(),
                Message = "User registered successfully"
            };
        }
    }
}
