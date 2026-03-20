using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MsunduziCitizenPortal.Models;

public partial class Issue
{
    public int IssueId { get; set; }

    public int UserId { get; set; }

    public int CategoryId { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public string? Location { get; set; }

    public string? Status { get; set; }

    public byte[]? ImageUrl { get; set; }

    [NotMapped]
    [Display(Name = "Image")]
    public string? ImageBase64 { get; set; }



    public DateTime? DateReported { get; set; }

    public virtual IssueCategory Category { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
