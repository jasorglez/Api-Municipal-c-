namespace MunicipalIncidentReporting.Api.Entities;

public class CitizenReport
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
    public string Status { get; set; } = "Received";
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public ICollection<ReportImage> Images { get; set; } = new List<ReportImage>();
    public ICollection<ReportStatusHistory> StatusHistory { get; set; } = new List<ReportStatusHistory>();
}
