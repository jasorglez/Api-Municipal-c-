namespace MunicipalIncidentReporting.Api.Entities;

public class ReportImage
{
    public int Id { get; set; }
    public int CitizenReportId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public DateTime UploadedAtUtc { get; set; }
    public CitizenReport CitizenReport { get; set; } = null!;
}
