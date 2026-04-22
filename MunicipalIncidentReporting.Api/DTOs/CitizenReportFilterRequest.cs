namespace MunicipalIncidentReporting.Api.DTOs;

public class CitizenReportFilterRequest
{
    public string? Status { get; set; }
    public string? Category { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public string? Search { get; set; }
}
