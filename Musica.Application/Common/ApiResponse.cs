namespace Musica.Application.Common
{
    public record ApiResponse<T>(
        bool isSuccess,
        string? Message = null,
        T? Data = default,
        string[]? Errors = null,
        object? Meta = null
    );
}
