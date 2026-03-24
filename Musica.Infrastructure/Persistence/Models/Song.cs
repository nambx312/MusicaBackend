using System;
using System.Collections.Generic;

namespace Musica.Infrastructure.Persistence.Models;

public partial class Song
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string? Artwork { get; set; }

    public int UploaderId { get; set; }

    public bool? IsPublic { get; set; }

    public string Path { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Like> Likes { get; set; } = new List<Like>();

    public virtual ICollection<PlaylistSong> PlaylistSongs { get; set; } = new List<PlaylistSong>();

    public virtual ICollection<SongArtist> SongArtists { get; set; } = new List<SongArtist>();

    public virtual ICollection<SongComment> SongComments { get; set; } = new List<SongComment>();

    public virtual ICollection<SongsDetail> SongsDetails { get; set; } = new List<SongsDetail>();

    public virtual User Uploader { get; set; } = null!;

    public virtual ICollection<UserSongLog> UserSongLogs { get; set; } = new List<UserSongLog>();
}
