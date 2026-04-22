using System.Security;
using MunicipalIncidentReporting.Api.DTOs;

namespace MunicipalIncidentReporting.Api.Services;

public class TwilioWhatsAppWebhookService : ITwilioWhatsAppWebhookService
{
    private readonly IWhatsAppWebhookService _whatsAppWebhookService;

    public TwilioWhatsAppWebhookService(IWhatsAppWebhookService whatsAppWebhookService)
    {
        _whatsAppWebhookService = whatsAppWebhookService;
    }

    public async Task<string> ProcessAsync(
        TwilioWhatsAppWebhookRequest request,
        CancellationToken cancellationToken = default)
    {
        var normalizedPhoneNumber = NormalizePhoneNumber(request.From);

        var response = await _whatsAppWebhookService.ProcessAsync(
            new WhatsAppWebhookRequest
            {
                PhoneNumber = normalizedPhoneNumber,
                CitizenName = request.ProfileName,
                MessageText = request.Body,
                ImageUrl = request.MediaUrl0,
                ImageContentType = request.MediaContentType0,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                Address = request.Address
            },
            cancellationToken);

        return BuildTwimlMessage(response.Message);
    }

    private static string NormalizePhoneNumber(string? from)
    {
        if (string.IsNullOrWhiteSpace(from))
        {
            return string.Empty;
        }

        const string whatsAppPrefix = "whatsapp:";
        return from.StartsWith(whatsAppPrefix, StringComparison.OrdinalIgnoreCase)
            ? from[whatsAppPrefix.Length..]
            : from;
    }

    private static string BuildTwimlMessage(string message)
    {
        var safeMessage = SecurityElement.Escape(message) ?? string.Empty;
        return $"""<?xml version="1.0" encoding="UTF-8"?><Response><Message>{safeMessage}</Message></Response>""";
    }
}
