using Microsoft.AspNetCore.Mvc;
using MunicipalIncidentReporting.Api.DTOs;
using MunicipalIncidentReporting.Api.Services;

namespace MunicipalIncidentReporting.Api.Controllers;

[ApiController]
[Route("api/twilio/whatsapp")]
public class TwilioWhatsAppWebhookController : ControllerBase
{
    private readonly ITwilioWhatsAppWebhookService _twilioWhatsAppWebhookService;

    public TwilioWhatsAppWebhookController(ITwilioWhatsAppWebhookService twilioWhatsAppWebhookService)
    {
        _twilioWhatsAppWebhookService = twilioWhatsAppWebhookService;
    }

    [HttpPost("webhook")]
    [Consumes("application/x-www-form-urlencoded")]
    [Produces("application/xml")]
    public async Task<IActionResult> Receive(
        [FromForm] TwilioWhatsAppWebhookRequest request,
        CancellationToken cancellationToken)
    {
        var xmlResponse = await _twilioWhatsAppWebhookService.ProcessAsync(request, cancellationToken);
        return Content(xmlResponse, "application/xml");
    }
}
