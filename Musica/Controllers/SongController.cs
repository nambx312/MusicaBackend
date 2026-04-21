using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Musica.Application.Commands.Song.Actions;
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
        [HttpGet("get-all-songs")]
        [Authorize]
        public async Task<IActionResult> GetAllSong()
        {
            var result = await _mediator.Send(new GetAllSongQuery());
            return Ok(result);
        }
        [HttpGet("get-song-by-id/{id}")]
        [Authorize]
        public async Task<IActionResult> GetSongById(int id)
        {
            var result = await _mediator.Send(new GetSongByIdQuery { Id = id });
            return Ok(result);
        }
        [HttpPost("get-song-by-search")]
        [Authorize]
        public async Task<IActionResult> GetSongBySearch([FromBody] GetSongSearchQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        [HttpPost("upload-song")]
        [Authorize]
        public async Task<IActionResult> UploadSong([FromForm] UploadSongCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
