using Microsoft.EntityFrameworkCore;
using MunicipalIncidentReporting.Api.Entities;

namespace MunicipalIncidentReporting.Api.DbContext;

public class MunicipalIncidentReportingDbContext : Microsoft.EntityFrameworkCore.DbContext
{
    public MunicipalIncidentReportingDbContext(DbContextOptions<MunicipalIncidentReportingDbContext> options)
        : base(options)
    {
    }

    public DbSet<CitizenReport> CitizenReports => Set<CitizenReport>();
    public DbSet<ReportImage> ReportImages => Set<ReportImage>();
    public DbSet<ReportStatusHistory> ReportStatusHistories => Set<ReportStatusHistory>();
    public DbSet<ChatSession> ChatSessions => Set<ChatSession>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CitizenReport>(entity =>
        {
            entity.ToTable("CitizenReports");
            entity.HasKey(report => report.Id);
            entity.Property(report => report.Folio).HasMaxLength(50).IsRequired();
            entity.Property(report => report.PhoneNumber).HasMaxLength(25).IsRequired();
            entity.Property(report => report.CitizenName).HasMaxLength(150).IsRequired();
            entity.Property(report => report.Description).HasMaxLength(2000).IsRequired();
            entity.Property(report => report.Category).HasMaxLength(100).IsRequired();
            entity.Property(report => report.Latitude).HasPrecision(9, 6);
            entity.Property(report => report.Longitude).HasPrecision(9, 6);
            entity.Property(report => report.Address).HasMaxLength(300).IsRequired();
            entity.Property(report => report.Status).HasMaxLength(50).IsRequired();
            entity.Property(report => report.CreatedAt).HasColumnType("datetime2").IsRequired();
            entity.Property(report => report.UpdatedAt).HasColumnType("datetime2").IsRequired();
            entity.HasIndex(report => report.Folio).IsUnique();
        });

        modelBuilder.Entity<ReportImage>(entity =>
        {
            entity.ToTable("ReportImages");
            entity.HasKey(image => image.Id);
            entity.Property(image => image.FileName).HasMaxLength(255).IsRequired();
            entity.Property(image => image.ContentType).HasMaxLength(100).IsRequired();
            entity.Property(image => image.Url).HasMaxLength(1000).IsRequired();
            entity.HasOne(image => image.CitizenReport)
                .WithMany(report => report.Images)
                .HasForeignKey(image => image.CitizenReportId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ReportStatusHistory>(entity =>
        {
            entity.ToTable("ReportStatusHistory");
            entity.HasKey(history => history.Id);
            entity.Property(history => history.Status).HasMaxLength(50).IsRequired();
            entity.Property(history => history.Notes).HasMaxLength(1000);
            entity.Property(history => history.ChangedBy).HasMaxLength(150).IsRequired();
            entity.HasOne(history => history.CitizenReport)
                .WithMany(report => report.StatusHistory)
                .HasForeignKey(history => history.CitizenReportId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ChatSession>(entity =>
        {
            entity.ToTable("ChatSessions");
            entity.HasKey(session => session.Id);
            entity.Property(session => session.PhoneNumber).HasMaxLength(25).IsRequired();
            entity.Property(session => session.CurrentStep).HasMaxLength(50).IsRequired();
            entity.Property(session => session.TempDescription).HasMaxLength(2000).IsRequired();
            entity.Property(session => session.TempImageUrl).HasMaxLength(1000).IsRequired();
            entity.Property(session => session.TempAddress).HasMaxLength(300).IsRequired();
            entity.Property(session => session.TempLatitude).HasPrecision(9, 6);
            entity.Property(session => session.TempLongitude).HasPrecision(9, 6);
            entity.Property(session => session.UpdatedAt).HasColumnType("datetime2").IsRequired();
            entity.HasIndex(session => session.PhoneNumber).IsUnique();
        });
    }
}
