using MunicipalIncidentReporting.Api.DTOs;

namespace MunicipalIncidentReporting.Api.Services;

public interface IWhatsAppWebhookService
{
    Task<WhatsAppWebhookResponse> ProcessAsync(WhatsAppWebhookRequest request, CancellationToken cancellationToken = default);
}
