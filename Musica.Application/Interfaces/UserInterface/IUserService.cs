using Musica.Application.Dtos.User;

namespace Musica.Application.Interfaces.UserInterface
{
    public interface IUserServicek
    {
        Task<LoginDto> LoginAsync(string username, string password);

        Task RegisterAsync(string username, string email, string password, string confirmPassword);

    }
}
