using System;
using System.Collections.Generic;

namespace MsunduziCitizenPortal.Models;

public partial class User
{
    public int UserId { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string? Password { get; set; }

    public int RoleId { get; set; }

    public virtual ICollection<ApplicantDocument> ApplicantDocuments { get; set; } = new List<ApplicantDocument>();

    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();

    public virtual ICollection<BusinessIdea> BusinessIdeas { get; set; } = new List<BusinessIdea>();

    public virtual ICollection<ChatMessage> ChatMessages { get; set; } = new List<ChatMessage>();

    public virtual ICollection<EducationalProfile> EducationalProfiles { get; set; } = new List<EducationalProfile>();

    public virtual ICollection<Issue> Issues { get; set; } = new List<Issue>();

    public virtual ICollection<NewsUpdate> NewsUpdates { get; set; } = new List<NewsUpdate>();

    public virtual Role Role { get; set; } = null!;
}
