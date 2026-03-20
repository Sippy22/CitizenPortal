using System;
using System.Collections.Generic;

namespace MsunduziCitizenPortal.Models;

public partial class Requirement
{
    public int RequirementsId { get; set; }

    public string RequirementsText { get; set; } = null!;

    public int? JobId { get; set; }

    public virtual Job? Job { get; set; }
}
