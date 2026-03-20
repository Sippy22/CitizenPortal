using System;
using System.Collections.Generic;

namespace MsunduziCitizenPortal.Models;

public partial class ApplicantDocument
{
    public int DocumentId { get; set; }

    public int UserId { get; set; }

    public string DocumentType { get; set; } = null!;

    public string FileName { get; set; } = null!;

    public byte[] FileContent { get; set; } = null!;

    public DateTime UploadedDate { get; set; }

    public virtual ICollection<ApplicationDocumentMap> ApplicationDocumentMaps { get; set; } = new List<ApplicationDocumentMap>();

    public virtual User User { get; set; } = null!;
}
