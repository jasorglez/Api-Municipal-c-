namespace MunicipalIncidentReporting.Api.DTOs;

public class ReportImageResponse
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public DateTime UploadedAtUtc { get; set; }
}
