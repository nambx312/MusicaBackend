using Musica.Application.Dtos.User;

namespace Musica.Application.Interfaces.User
{
    public interface IUserService
    {
        Task<LoginDto> LoginAsync(string username, string password);
    }
}
