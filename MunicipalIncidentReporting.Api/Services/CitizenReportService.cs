using MunicipalIncidentReporting.Api.DTOs;
using MunicipalIncidentReporting.Api.Entities;
using MunicipalIncidentReporting.Api.Repositories;

namespace MunicipalIncidentReporting.Api.Services;

public class CitizenReportService : ICitizenReportService
{
    private readonly ICitizenReportRepository _citizenReportRepository;

    public CitizenReportService(ICitizenReportRepository citizenReportRepository)
    {
        _citizenReportRepository = citizenReportRepository;
    }

    public async Task<CitizenReportResponse> CreateAsync(
        CreateCitizenReportRequest request,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var initialStatus = "Received";

        var report = new CitizenReport
        {
            Folio = $"MIR-{now:yyyyMMddHHmmssfff}",
            PhoneNumber = request.PhoneNumber.Trim(),
            CitizenName = request.CitizenName.Trim(),
            Description = request.Description.Trim(),
            Category = request.Category.Trim(),
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            Address = request.Address.Trim(),
            Status = initialStatus,
            CreatedAt = now,
            UpdatedAt = now,
            Images = request.Images.Select(image => new ReportImage
            {
                FileName = image.FileName.Trim(),
                ContentType = image.ContentType.Trim(),
                Url = image.Url.Trim(),
                UploadedAtUtc = now
            }).ToList(),
            StatusHistory = new List<ReportStatusHistory>
            {
                new()
                {
                    Status = initialStatus,
                    Notes = "Report created by citizen.",
                    ChangedBy = "System",
                    ChangedAtUtc = now
                }
            }
        };

        var createdReport = await _citizenReportRepository.AddAsync(report, cancellationToken);
        return MapToResponse(createdReport);
    }

    public async Task<CitizenReportResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var report = await _citizenReportRepository.GetByIdAsync(id, cancellationToken);
        return report is null ? null : MapToResponse(report);
    }

    public async Task<IReadOnlyList<CitizenReportResponse>> GetFilteredAsync(
        CitizenReportFilterRequest filter,
        CancellationToken cancellationToken = default)
    {
        var reports = await _citizenReportRepository.GetFilteredAsync(filter, cancellationToken);
        return reports.Select(MapToResponse).ToList();
    }

    public async Task<CitizenReportResponse?> UpdateStatusAsync(
        int id,
        UpdateReportStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        var status = request.Status.Trim();
        if (string.IsNullOrWhiteSpace(status))
        {
            return null;
        }

        var updatedReport = await _citizenReportRepository.UpdateStatusAsync(
            id,
            status,
            string.IsNullOrWhiteSpace(request.Notes) ? $"Status changed to {status}." : request.Notes.Trim(),
            string.IsNullOrWhiteSpace(request.ChangedBy) ? "Admin" : request.ChangedBy.Trim(),
            cancellationToken);

        return updatedReport is null ? null : MapToResponse(updatedReport);
    }

    private static CitizenReportResponse MapToResponse(CitizenReport report)
    {
        return new CitizenReportResponse
        {
            Id = report.Id,
            Folio = report.Folio,
            PhoneNumber = report.PhoneNumber,
            CitizenName = report.CitizenName,
            Description = report.Description,
            Category = report.Category,
            Latitude = report.Latitude,
            Longitude = report.Longitude,
            Address = report.Address,
            Status = report.Status,
            CreatedAt = report.CreatedAt,
            UpdatedAt = report.UpdatedAt,
            Images = report.Images.Select(image => new ReportImageResponse
            {
                Id = image.Id,
                FileName = image.FileName,
                ContentType = image.ContentType,
                Url = image.Url,
                UploadedAtUtc = image.UploadedAtUtc
            }).ToList(),
            StatusHistory = report.StatusHistory
                .OrderByDescending(history => history.ChangedAtUtc)
                .Select(history => new ReportStatusHistoryResponse
                {
                    Id = history.Id,
                    Status = history.Status,
                    Notes = history.Notes,
                    ChangedBy = history.ChangedBy,
                    ChangedAtUtc = history.ChangedAtUtc
                }).ToList()
        };
    }
}
