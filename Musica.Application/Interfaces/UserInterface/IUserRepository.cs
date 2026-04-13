using Musica.Application.Dtos.UserDto;
using Musica.Domain.Entities;

namespace Musica.Application.Interfaces.UserInterface
{
    public interface IUserRepository
    {
       Task<User> AddAsync(User user);
       Task<UserDto> GetByUsernameAsync(string username);

       Task<List<UserSearchResultDto>> GetUserBySearch(string query, CancellationToken ct = default);

    }
}
