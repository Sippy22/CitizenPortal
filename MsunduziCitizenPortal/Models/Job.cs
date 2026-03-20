using System;
using System.Collections.Generic;

namespace MsunduziCitizenPortal.Models;

public partial class Job
{
    public int JobId { get; set; }

    public string Title { get; set; } = null!;

    public int? DepartmentId { get; set; }

    public int? EmployerId { get; set; }

    public string Description { get; set; } = null!;

    public string Location { get; set; } = null!;

    public int JobTypeId { get; set; }

    public string? SalaryRange { get; set; }

    public DateOnly? ClosingDate { get; set; }

    public DateOnly PostedDate { get; set; }

    public string? ContactEmail { get; set; }

    public string? ApplicationLink { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();

    public virtual Department? Department { get; set; }

    public virtual Employer? Employer { get; set; }

    public virtual JobType JobType { get; set; } = null!;

    public virtual ICollection<Requirement> Requirements { get; set; } = new List<Requirement>();
}
