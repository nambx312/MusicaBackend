using FluentValidation;

namespace Musica.Application.Queries.Song.Validators
{
    public class GetSongSearchQueryValidator : AbstractValidator<GetSongSearchQuery>
    {
        public GetSongSearchQueryValidator()
        {
            RuleFor(x => x.Query)
                .NotEmpty().WithMessage("Search query is required");
        }
    }
}
