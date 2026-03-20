using System;
using System.Collections.Generic;

namespace MsunduziCitizenPortal.Models;

public partial class Application
{
    public int ApplicationId { get; set; }

    public int UserId { get; set; }

    public int JobId { get; set; }

    public string Status { get; set; } = null!;

    public DateTime SubmittedDate { get; set; }

    public string? Notes { get; set; }

    public virtual ICollection<ApplicationDocumentMap> ApplicationDocumentMaps { get; set; } = new List<ApplicationDocumentMap>();

    public virtual Job Job { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
