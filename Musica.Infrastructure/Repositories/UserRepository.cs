using Microsoft.EntityFrameworkCore;
using Musica.Application.Dtos.UserDto;
using Musica.Application.Interfaces.UserInterface;
using Musica.Domain.Entities;
using Musica.Infrastructure.Persistence.Models;
using dbUser = Musica.Infrastructure.Persistence.Models.User;
using User = Musica.Domain.Entities.User;

namespace Musica.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly MusicaDbContext _context;
        public UserRepository(MusicaDbContext context)
        {
            _context = context;
        }
        public async Task<User> AddAsync(User user)
        {
            var dto = new dbUser
            {
                Username = user.Username,
                Email = user.Email,
                Password = user.Password,
                CreatedAt = DateTime.UtcNow,
            };

            dto.Id = new Random().Next(1, 1000000);

            await _context.Users.AddAsync(dto);
            await _context.SaveChangesAsync();

            return new User(
                dto.Id,
                dto.Username,
                dto.Email,
                dto.Password,
                false
            );
        }

        public async Task<UserDto> GetByUsernameAsync(string username) 
        {
            var dbUser = await _context.Users
                                       .AsNoTracking()
                                       .FirstOrDefaultAsync(u => u.Username == username);

            if (dbUser == null)
            {
                throw new Exception("User not found");
            }

            return new UserDto
            {
                Id = dbUser.Id,
                Username = dbUser.Username ?? string.Empty,
                Password = dbUser.Password,
                Email = dbUser.Email ?? string.Empty,
                IsVerified = dbUser.IsVerified ?? false,
                ProfilePicture = dbUser.ProfilePicture,
                HeaderPicture = dbUser.HeaderPicture,
                Bio = dbUser.Bio,
                Country = dbUser.Country,
                Province = dbUser.Province,
                CreatedAt = dbUser.CreatedAt ?? DateTime.UtcNow
            };
        }

        public async Task<List<UserSearchResultDto>> GetUserBySearch(string query, CancellationToken ct = default)
        {
            var user = await _context.Users
                .Where(u => u.Username.Contains(query))
                .Select(u => new UserSearchResultDto
                {
                    Id = u.Id,
                    Username = u.Username ?? string.Empty,
                    ProfilePicture = u.ProfilePicture,
                    IsVerified = u.IsVerified ?? false
                })
                .ToListAsync(ct);

            return user;
        }
    }
}