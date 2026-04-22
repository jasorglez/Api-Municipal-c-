namespace MunicipalIncidentReporting.Api.DTOs;

public class WhatsAppWebhookResponse
{
    public string PhoneNumber { get; set; } = string.Empty;
    public string CurrentStep { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? Folio { get; set; }
    public DateTime ReceivedAtUtc { get; set; }
}
