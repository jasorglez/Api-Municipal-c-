using MunicipalIncidentReporting.Api.DTOs;

namespace MunicipalIncidentReporting.Api.Services;

public interface ICitizenReportService
{
    Task<CitizenReportResponse> CreateAsync(CreateCitizenReportRequest request, CancellationToken cancellationToken = default);
    Task<CitizenReportResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CitizenReportResponse>> GetFilteredAsync(CitizenReportFilterRequest filter, CancellationToken cancellationToken = default);
    Task<CitizenReportResponse?> UpdateStatusAsync(int id, UpdateReportStatusRequest request, CancellationToken cancellationToken = default);
}
