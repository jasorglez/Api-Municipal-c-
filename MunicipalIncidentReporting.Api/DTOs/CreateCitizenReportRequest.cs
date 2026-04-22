namespace MunicipalIncidentReporting.Api.DTOs;

public class CreateCitizenReportRequest
{
    public string CitizenName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public List<CreateReportImageRequest> Images { get; set; } = new();
}
