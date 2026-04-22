namespace MunicipalIncidentReporting.Api.DTOs;

public class CreateReportImageRequest
{
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}
