namespace MunicipalIncidentReporting.Api.Services;

public interface ITwilioWhatsAppWebhookService
{
    Task<string> ProcessAsync(DTOs.TwilioWhatsAppWebhookRequest request, CancellationToken cancellationToken = default);
}
