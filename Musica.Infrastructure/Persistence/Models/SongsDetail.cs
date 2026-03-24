using System;
using System.Collections.Generic;

namespace Musica.Infrastructure.Persistence.Models;

public partial class SongsDetail
{
    public int Id { get; set; }

    public int SongId { get; set; }

    public string? Bio { get; set; }

    public int Duration { get; set; }

    public int? Likes { get; set; }

    public int? Plays { get; set; }

    public int? Genre { get; set; }

    public virtual Song Song { get; set; } = null!;
}
