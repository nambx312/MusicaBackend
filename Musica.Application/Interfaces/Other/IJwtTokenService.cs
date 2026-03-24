namespace Musica.Application.Interfaces.Other
{
    public interface IJwtTokenService
    {
        string GenerateToken(string userId, string username);
    }
}
