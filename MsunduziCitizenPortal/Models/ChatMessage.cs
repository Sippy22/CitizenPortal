using System;
using System.Collections.Generic;

namespace MsunduziCitizenPortal.Models;

public partial class ChatMessage
{
    public int ChatId { get; set; }

    public int? UserId { get; set; }

    public string? Sender { get; set; }

    public string? MessageText { get; set; }

    public DateTime? Timestamp { get; set; }

    public virtual User? User { get; set; }
}
