using MediatR;
using Microsoft.AspNetCore.Mvc;
using Musica.Application.Queries.Song;

namespace Musica.Controllers
{
    [ApiController]
    [Route("/api/songs")]
    public class SongController : Controller
    {
        private readonly IMediator _mediator;
        public SongController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet("getAllSongs")]
        public async Task<IActionResult> GetAllSong()
        {
            var result = await _mediator.Send(new GetAllSongQuery());
            return Ok(result);
        }
    }
}
