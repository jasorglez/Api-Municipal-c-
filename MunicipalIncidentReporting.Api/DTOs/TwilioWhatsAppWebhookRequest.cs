using Microsoft.AspNetCore.Mvc;

namespace MunicipalIncidentReporting.Api.DTOs;

public class TwilioWhatsAppWebhookRequest
{
    [FromForm(Name = "From")]
    public string? From { get; set; }

    [FromForm(Name = "ProfileName")]
    public string? ProfileName { get; set; }

    [FromForm(Name = "Body")]
    public string? Body { get; set; }

    [FromForm(Name = "NumMedia")]
    public string? NumMedia { get; set; }

    [FromForm(Name = "MediaUrl0")]
    public string? MediaUrl0 { get; set; }

    [FromForm(Name = "MediaContentType0")]
    public string? MediaContentType0 { get; set; }

    [FromForm(Name = "Latitude")]
    public decimal? Latitude { get; set; }

    [FromForm(Name = "Longitude")]
    public decimal? Longitude { get; set; }

    [FromForm(Name = "Address")]
    public string? Address { get; set; }
}
