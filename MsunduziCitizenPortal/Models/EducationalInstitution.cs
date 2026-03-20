using System;
using System.Collections.Generic;

namespace MsunduziCitizenPortal.Models;

public partial class EducationalInstitution
{
    public int InstitutionId { get; set; }

    public string Name { get; set; } = null!;

    public string Type { get; set; } = null!;

    public string Location { get; set; } = null!;

    public string? Address { get; set; }

    public string? ContactNumber { get; set; }

    public string? Website { get; set; }

    public string? Programs { get; set; }

    public bool IsActive { get; set; }
}
