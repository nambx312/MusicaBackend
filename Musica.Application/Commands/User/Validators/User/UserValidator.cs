namespace Musica.Application.Commands.User.Validators.User
{
    public class UserValidator
    {
        public bool Validate(string username, string password)
        {
            return !string.IsNullOrWhiteSpace(username)
                && !string.IsNullOrWhiteSpace(password);
        }

        public bool ValidateUsername(string username)
        {
            return !string.IsNullOrWhiteSpace(username) && username.Length >= 5;
        }
    }
}