using BCrypt.Net;
using Musica.Application.Dtos.User;
using Musica.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;

namespace Musica.Application.Commands.User.Validators.User
{
    public class UserValidator
    {
        private readonly MusicaDbContext _dbContext;

        public UserValidator(MusicaDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<LoginDto?> ValidateAsync(string username, string password)
        {
            // 1️⃣ Lấy user theo username
            var user = await _dbContext.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
                return null;

            // 2️⃣ Kiểm tra password hash
            if (!BCrypt.Net.BCrypt.Verify(password, user.Password))
                return null;

            // 3️⃣ Trả về DTO
            return new LoginDto
            {
                Id = user.Id,       // int
                Username = user.Username
            };
        }
    }
}