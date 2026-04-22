namespace MunicipalIncidentReporting.Api.DTOs;

public class ReportStatusHistoryResponse
{
    public int Id { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public string ChangedBy { get; set; } = string.Empty;
    public DateTime ChangedAtUtc { get; set; }
}
