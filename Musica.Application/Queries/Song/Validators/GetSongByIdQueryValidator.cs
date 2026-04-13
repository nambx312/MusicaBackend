using FluentValidation;

namespace Musica.Application.Queries.Song.Validators
{
    public class GetSongByIdQueryValidator : AbstractValidator<GetSongByIdQuery>
    {
        public GetSongByIdQueryValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id is required");
        }
    }
}
