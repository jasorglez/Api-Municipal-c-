using MunicipalIncidentReporting.Api.DTOs;
using MunicipalIncidentReporting.Api.Entities;

namespace MunicipalIncidentReporting.Api.Repositories;

public interface ICitizenReportRepository
{
    Task<CitizenReport> AddAsync(CitizenReport report, CancellationToken cancellationToken = default);
    Task<CitizenReport?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CitizenReport>> GetFilteredAsync(CitizenReportFilterRequest filter, CancellationToken cancellationToken = default);
    Task<CitizenReport?> UpdateStatusAsync(
        int id,
        string status,
        string notes,
        string changedBy,
        CancellationToken cancellationToken = default);
}
