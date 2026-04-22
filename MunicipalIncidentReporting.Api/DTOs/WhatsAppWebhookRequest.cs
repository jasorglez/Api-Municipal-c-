namespace MunicipalIncidentReporting.Api.DTOs;

public class WhatsAppWebhookRequest
{
    public string PhoneNumber { get; set; } = string.Empty;
    public string? CitizenName { get; set; }
    public string? MessageText { get; set; }
    public string? ImageUrl { get; set; }
    public string? ImageContentType { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public string? Address { get; set; }
}
