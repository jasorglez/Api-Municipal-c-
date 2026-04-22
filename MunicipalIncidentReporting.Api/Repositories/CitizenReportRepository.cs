using Microsoft.EntityFrameworkCore;
using MunicipalIncidentReporting.Api.DbContext;
using MunicipalIncidentReporting.Api.DTOs;
using MunicipalIncidentReporting.Api.Entities;

namespace MunicipalIncidentReporting.Api.Repositories;

public class CitizenReportRepository : ICitizenReportRepository
{
    private readonly MunicipalIncidentReportingDbContext _dbContext;

    public CitizenReportRepository(MunicipalIncidentReportingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<CitizenReport> AddAsync(CitizenReport report, CancellationToken cancellationToken = default)
    {
        _dbContext.CitizenReports.Add(report);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return report;
    }

    public async Task<CitizenReport?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.CitizenReports
            .Include(report => report.Images)
            .Include(report => report.StatusHistory.OrderByDescending(history => history.ChangedAtUtc))
            .FirstOrDefaultAsync(report => report.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<CitizenReport>> GetFilteredAsync(
        CitizenReportFilterRequest filter,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.CitizenReports
            .Include(report => report.Images)
            .Include(report => report.StatusHistory.OrderByDescending(history => history.ChangedAtUtc))
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            var status = filter.Status.Trim();
            query = query.Where(report => report.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(filter.Category))
        {
            var category = filter.Category.Trim();
            query = query.Where(report => report.Category == category);
        }

        if (filter.DateFrom.HasValue)
        {
            query = query.Where(report => report.CreatedAt >= filter.DateFrom.Value);
        }

        if (filter.DateTo.HasValue)
        {
            var dateToExclusive = filter.DateTo.Value.Date.AddDays(1);
            query = query.Where(report => report.CreatedAt < dateToExclusive);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim();
            query = query.Where(report =>
                report.Folio.Contains(search) ||
                report.PhoneNumber.Contains(search));
        }

        return await query
            .OrderByDescending(report => report.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<CitizenReport?> UpdateStatusAsync(
        int id,
        string status,
        string notes,
        string changedBy,
        CancellationToken cancellationToken = default)
    {
        var report = await _dbContext.CitizenReports
            .Include(existingReport => existingReport.Images)
            .Include(existingReport => existingReport.StatusHistory)
            .FirstOrDefaultAsync(existingReport => existingReport.Id == id, cancellationToken);

        if (report is null)
        {
            return null;
        }

        var now = DateTime.UtcNow;
        report.Status = status;
        report.UpdatedAt = now;
        report.StatusHistory.Add(new ReportStatusHistory
        {
            CitizenReportId = report.Id,
            Status = status,
            Notes = notes,
            ChangedBy = changedBy,
            ChangedAtUtc = now
        });

        await _dbContext.SaveChangesAsync(cancellationToken);

        return await _dbContext.CitizenReports
            .Include(updatedReport => updatedReport.Images)
            .Include(updatedReport => updatedReport.StatusHistory.OrderByDescending(history => history.ChangedAtUtc))
            .FirstAsync(updatedReport => updatedReport.Id == id, cancellationToken);
    }
}
