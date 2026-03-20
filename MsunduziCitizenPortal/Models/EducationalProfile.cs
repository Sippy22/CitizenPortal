using System;
using System.Collections.Generic;

namespace MsunduziCitizenPortal.Models;

public partial class EducationalProfile
{
    public int ProfileId { get; set; }

    public int UserId { get; set; }

    public int Age { get; set; }

    public string CurrentLocation { get; set; } = null!;

    public int LastCompletedGrade { get; set; }

    public string? MatricResults { get; set; }

    public string? TertiaryQualification { get; set; }

    public string StudyGoal { get; set; } = null!;

    public string? CareerGoal { get; set; }

    public string? Challenges { get; set; }

    public string? AiRecommendations { get; set; }

    public DateTime CreatedDate { get; set; }

    public virtual User User { get; set; } = null!;
}
