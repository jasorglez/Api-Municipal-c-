namespace MunicipalIncidentReporting.Api.Entities;

public class ChatSession
{
    public int Id { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string CurrentStep { get; set; } = string.Empty;
    public string TempDescription { get; set; } = string.Empty;
    public string TempImageUrl { get; set; } = string.Empty;
    public string TempAddress { get; set; } = string.Empty;
    public decimal? TempLatitude { get; set; }
    public decimal? TempLongitude { get; set; }
    public DateTime UpdatedAt { get; set; }
}
