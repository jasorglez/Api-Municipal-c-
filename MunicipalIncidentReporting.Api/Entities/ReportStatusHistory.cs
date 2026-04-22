namespace MunicipalIncidentReporting.Api.Entities;

public class ReportStatusHistory
{
    public int Id { get; set; }
    public int CitizenReportId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public string ChangedBy { get; set; } = string.Empty;
    public DateTime ChangedAtUtc { get; set; }
    public CitizenReport CitizenReport { get; set; } = null!;
}
