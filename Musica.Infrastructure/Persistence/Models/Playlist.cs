using System;
using System.Collections.Generic;

namespace Musica.Infrastructure.Persistence.Models;

public partial class Playlist
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Artwork { get; set; }

    public int? CreatorId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool? IsCms { get; set; }

    public int? IdGenre { get; set; }

    public virtual User? Creator { get; set; }

    public virtual ICollection<PlaylistSong> PlaylistSongs { get; set; } = new List<PlaylistSong>();
}
