using System;
using System.Collections.Generic;

namespace Musica.Infrastructure.Persistence.Models;

public partial class UserSongLog
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int SongId { get; set; }

    public int? ListenCount { get; set; }

    public DateTime? LastListenedAt { get; set; }

    public virtual Song Song { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
