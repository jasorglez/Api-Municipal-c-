namespace MunicipalIncidentReporting.Api.DTOs;

public class CitizenReportResponse
{
    public int Id { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string CitizenName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public string Address { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<ReportImageResponse> Images { get; set; } = new();
    public List<ReportStatusHistoryResponse> StatusHistory { get; set; } = new();
}
