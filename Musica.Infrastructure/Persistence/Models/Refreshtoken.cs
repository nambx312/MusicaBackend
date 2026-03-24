using System;
using System.Collections.Generic;

namespace Musica.Infrastructure.Persistence.Models;

public partial class Refreshtoken
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string RefreshToken1 { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
