using System;
using System.Collections.Generic;

namespace MsunduziCitizenPortal.Models;

public partial class Alert
{
    public int AlertId { get; set; }

    public string? Title { get; set; }

    public string? Message { get; set; }

    public string? AlertType { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedDate { get; set; }
}
