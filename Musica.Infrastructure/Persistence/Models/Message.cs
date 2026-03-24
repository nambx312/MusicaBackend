using System;
using System.Collections.Generic;

namespace Musica.Infrastructure.Persistence.Models;

public partial class Message
{
    public int Id { get; set; }

    public int SendId { get; set; }

    public int ReceiveId { get; set; }

    public string RoomId { get; set; } = null!;

    public string Message1 { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public virtual User Receive { get; set; } = null!;

    public virtual User Send { get; set; } = null!;
}
