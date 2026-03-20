using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace MsunduziCitizenPortal.Models;

public partial class MsunduziCitizenPortalContext : DbContext
{
    public MsunduziCitizenPortalContext()
    {
    }

    public MsunduziCitizenPortalContext(DbContextOptions<MsunduziCitizenPortalContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Alert> Alerts { get; set; }

    public virtual DbSet<ApplicantDocument> ApplicantDocuments { get; set; }

    public virtual DbSet<Application> Applications { get; set; }

    public virtual DbSet<ApplicationDocumentMap> ApplicationDocumentMaps { get; set; }

    public virtual DbSet<BusinessCategory> BusinessCategories { get; set; }

    public virtual DbSet<BusinessIdea> BusinessIdeas { get; set; }

    public virtual DbSet<ChatMessage> ChatMessages { get; set; }

    public virtual DbSet<ContactMessage> ContactMessages { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<EducationalInstitution> EducationalInstitutions { get; set; }

    public virtual DbSet<EducationalProfile> EducationalProfiles { get; set; }

    public virtual DbSet<Employer> Employers { get; set; }

    public virtual DbSet<Issue> Issues { get; set; }

    public virtual DbSet<IssueCategory> IssueCategories { get; set; }

    public virtual DbSet<Job> Jobs { get; set; }

    public virtual DbSet<JobType> JobTypes { get; set; }

    public virtual DbSet<NewsUpdate> NewsUpdates { get; set; }

    public virtual DbSet<Requirement> Requirements { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=NTANDO\\SQLEXPRESS;Database=MsunduziCitizenPortal;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=180;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Alert>(entity =>
        {
            entity.HasKey(e => e.AlertId).HasName("PK__Alerts__EBB16AEDCA76BB19");

            entity.Property(e => e.AlertId).HasColumnName("AlertID");
            entity.Property(e => e.AlertType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ApplicantDocument>(entity =>
        {
            entity.HasKey(e => e.DocumentId).HasName("PK__Applican__1ABEEF0F66CE17B7");

            entity.Property(e => e.DocumentType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.FileName)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.UploadedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.User).WithMany(p => p.ApplicantDocuments)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ApplicantDocuments_Users");
        });

        modelBuilder.Entity<Application>(entity =>
        {
            entity.HasKey(e => e.ApplicationId).HasName("PK__Applicat__C93A4C99578DC91D");

            entity.Property(e => e.Notes)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("Submitted");
            entity.Property(e => e.SubmittedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Job).WithMany(p => p.Applications)
                .HasForeignKey(d => d.JobId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Applications_Jobs");

            entity.HasOne(d => d.User).WithMany(p => p.Applications)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Applications_Users");
        });

        modelBuilder.Entity<ApplicationDocumentMap>(entity =>
        {
            entity.HasKey(e => e.MapId).HasName("PK__Applicat__3265E21BC45BA170");

            entity.ToTable("ApplicationDocumentMap");

            entity.HasOne(d => d.Application).WithMany(p => p.ApplicationDocumentMaps)
                .HasForeignKey(d => d.ApplicationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DocMap_Application");

            entity.HasOne(d => d.Document).WithMany(p => p.ApplicationDocumentMaps)
                .HasForeignKey(d => d.DocumentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DocMap_Document");
        });

        modelBuilder.Entity<BusinessCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK__Business__19093A0B15D9AE1D");

            entity.ToTable("BusinessCategory");

            entity.Property(e => e.CategoryName).HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
        });

        modelBuilder.Entity<BusinessIdea>(entity =>
        {
            entity.HasKey(e => e.BusinessIdeaId).HasName("PK__Business__D954E5541BEA865F");

            entity.ToTable("BusinessIdea");

            entity.Property(e => e.BusinessCategory).HasMaxLength(100);
            entity.Property(e => e.BusinessDescription).HasMaxLength(500);
            entity.Property(e => e.SubmittedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.User).WithMany(p => p.BusinessIdeas)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BusinessI__UserI__00200768");
        });

        modelBuilder.Entity<ChatMessage>(entity =>
        {
            entity.HasKey(e => e.ChatId).HasName("PK__ChatMess__A9FBE6266F4B14DC");

            entity.Property(e => e.ChatId).HasColumnName("ChatID");
            entity.Property(e => e.Sender)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Timestamp).HasColumnType("datetime");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.ChatMessages)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__ChatMessa__UserI__49C3F6B7");
        });

        modelBuilder.Entity<ContactMessage>(entity =>
        {
            entity.HasKey(e => e.MessageId).HasName("PK__ContactM__C87C037CDCF5533E");

            entity.Property(e => e.MessageId).HasColumnName("MessageID");
            entity.Property(e => e.DateSent).HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.FullName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Subject)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DepartmentId).HasName("PK__Departme__B2079BCDF456909C");

            entity.Property(e => e.DepartmentId).HasColumnName("DepartmentID");
            entity.Property(e => e.DepartmentName).HasMaxLength(150);
        });

        modelBuilder.Entity<EducationalInstitution>(entity =>
        {
            entity.HasKey(e => e.InstitutionId).HasName("PK__Educatio__8DF6B6AD57F78B9B");

            entity.ToTable("EducationalInstitution");

            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.ContactNumber).HasMaxLength(20);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Location).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.Type).HasMaxLength(50);
            entity.Property(e => e.Website).HasMaxLength(200);
        });

        modelBuilder.Entity<EducationalProfile>(entity =>
        {
            entity.HasKey(e => e.ProfileId).HasName("PK__Educatio__290C88E4CE14D687");

            entity.ToTable("EducationalProfile");

            entity.Property(e => e.CareerGoal).HasMaxLength(500);
            entity.Property(e => e.Challenges).HasMaxLength(500);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CurrentLocation).HasMaxLength(100);
            entity.Property(e => e.MatricResults).HasMaxLength(100);
            entity.Property(e => e.StudyGoal).HasMaxLength(200);
            entity.Property(e => e.TertiaryQualification).HasMaxLength(200);

            entity.HasOne(d => d.User).WithMany(p => p.EducationalProfiles)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Education__UserI__06CD04F7");
        });

        modelBuilder.Entity<Employer>(entity =>
        {
            entity.HasKey(e => e.EmployerId).HasName("PK__Employer__CA445241810575F9");

            entity.Property(e => e.EmployerId).HasColumnName("EmployerID");
            entity.Property(e => e.ContactEmail).HasMaxLength(150);
            entity.Property(e => e.EmployerName).HasMaxLength(200);
            entity.Property(e => e.Website).HasMaxLength(500);
        });

        modelBuilder.Entity<Issue>(entity =>
        {
            entity.HasKey(e => e.IssueId).HasName("PK__Issues__6C861624DF04D5E3");

            entity.Property(e => e.IssueId).HasColumnName("IssueID");
            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
            entity.Property(e => e.DateReported).HasColumnType("datetime");
            entity.Property(e => e.Location)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.Category).WithMany(p => p.Issues)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Issues__Category__403A8C7D");

            entity.HasOne(d => d.User).WithMany(p => p.Issues)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Issues__UserID__3F466844");
        });

        modelBuilder.Entity<IssueCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK__IssueCat__19093A2B6ACBDF1E");

            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
            entity.Property(e => e.CategoryName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Job>(entity =>
        {
            entity.HasKey(e => e.JobId).HasName("PK__Jobs__056690E234A36E25");

            entity.Property(e => e.JobId).HasColumnName("JobID");
            entity.Property(e => e.ApplicationLink).HasMaxLength(500);
            entity.Property(e => e.ContactEmail).HasMaxLength(150);
            entity.Property(e => e.DepartmentId).HasColumnName("DepartmentID");
            entity.Property(e => e.EmployerId).HasColumnName("EmployerID");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.JobTypeId).HasColumnName("JobTypeID");
            entity.Property(e => e.Location).HasMaxLength(150);
            entity.Property(e => e.SalaryRange).HasMaxLength(100);
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.Department).WithMany(p => p.Jobs)
                .HasForeignKey(d => d.DepartmentId)
                .HasConstraintName("FK__Jobs__Department__656C112C");

            entity.HasOne(d => d.Employer).WithMany(p => p.Jobs)
                .HasForeignKey(d => d.EmployerId)
                .HasConstraintName("FK__Jobs__EmployerID__66603565");

            entity.HasOne(d => d.JobType).WithMany(p => p.Jobs)
                .HasForeignKey(d => d.JobTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Jobs__JobTypeID__68487DD7");
        });

        modelBuilder.Entity<JobType>(entity =>
        {
            entity.HasKey(e => e.JobTypeId).HasName("PK__JobTypes__E1F4624DEDFE65CA");

            entity.Property(e => e.JobTypeId).HasColumnName("JobTypeID");
            entity.Property(e => e.TypeName).HasMaxLength(50);
        });

        modelBuilder.Entity<NewsUpdate>(entity =>
        {
            entity.HasKey(e => e.NewsId).HasName("PK__NewsUpda__954EBDD3A93EAA65");

            entity.Property(e => e.NewsId).HasColumnName("NewsID");
            entity.Property(e => e.PublishedDate).HasColumnType("datetime");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.NewsUpdates)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK__NewsUpdat__Creat__4316F928");
        });

        modelBuilder.Entity<Requirement>(entity =>
        {
            entity.HasKey(e => e.RequirementsId).HasName("PK__Requirem__CA9962C50E43C42F");

            entity.Property(e => e.RequirementsId).HasColumnName("RequirementsID");
            entity.Property(e => e.JobId).HasColumnName("JobID");

            entity.HasOne(d => d.Job).WithMany(p => p.Requirements)
                .HasForeignKey(d => d.JobId)
                .HasConstraintName("FK_Jobs_Requirements");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Roles__8AFACE3A0382E930");

            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.RoleName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CCACFA830F5D");

            entity.HasIndex(e => e.Email, "UQ__Users__A9D1053453E7DF08").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.FirstName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.RoleId).HasColumnName("RoleID");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Users__RoleID__3A81B327");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
