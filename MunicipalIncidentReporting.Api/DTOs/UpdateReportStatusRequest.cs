namespace MunicipalIncidentReporting.Api.DTOs;

public class UpdateReportStatusRequest
{
    public string Status { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public string ChangedBy { get; set; } = string.Empty;
}
