using System;
using System.Collections.Generic;

namespace MsunduziCitizenPortal.Models;

public partial class ContactMessage
{
    public int MessageId { get; set; }

    public string? FullName { get; set; }

    public string? Email { get; set; }

    public string? Subject { get; set; }

    public string? MessageBody { get; set; }

    public DateTime? DateSent { get; set; }
}
