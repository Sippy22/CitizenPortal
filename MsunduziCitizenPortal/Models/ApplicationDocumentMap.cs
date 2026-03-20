using System;
using System.Collections.Generic;

namespace MsunduziCitizenPortal.Models;

public partial class ApplicationDocumentMap
{
    public int MapId { get; set; }

    public int ApplicationId { get; set; }

    public int DocumentId { get; set; }

    public virtual Application Application { get; set; } = null!;

    public virtual ApplicantDocument Document { get; set; } = null!;
}
