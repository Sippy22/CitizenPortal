using System;
using System.Collections.Generic;

namespace MsunduziCitizenPortal.Models;

public partial class Employer
{
    public int EmployerId { get; set; }

    public string EmployerName { get; set; } = null!;

    public string? ContactEmail { get; set; }

    public string? Website { get; set; }

    public virtual ICollection<Job> Jobs { get; set; } = new List<Job>();
}
