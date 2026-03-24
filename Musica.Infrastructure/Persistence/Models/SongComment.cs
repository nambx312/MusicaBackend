using System;
using System.Collections.Generic;

namespace Musica.Infrastructure.Persistence.Models;

public partial class SongComment
{
    public int Id { get; set; }

    public int SongId { get; set; }

    public int UserId { get; set; }

    public string Content { get; set; } = null!;

    public int? ParentId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<SongComment> InverseParent { get; set; } = new List<SongComment>();

    public virtual SongComment? Parent { get; set; }

    public virtual Song Song { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
