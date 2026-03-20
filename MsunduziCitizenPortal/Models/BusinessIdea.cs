using System;
using System.Collections.Generic;

namespace MsunduziCitizenPortal.Models;

public partial class BusinessIdea
{
    public int BusinessIdeaId { get; set; }

    public int UserId { get; set; }

    public string BusinessCategory { get; set; } = null!;

    public string BusinessDescription { get; set; } = null!;

    public string? AiGuidance { get; set; }

    public DateTime SubmittedDate { get; set; }

    public virtual User User { get; set; } = null!;
}
