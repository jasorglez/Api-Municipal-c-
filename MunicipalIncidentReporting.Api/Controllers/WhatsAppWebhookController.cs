using Microsoft.AspNetCore.Mvc;
using MunicipalIncidentReporting.Api.DTOs;
using MunicipalIncidentReporting.Api.Services;

namespace MunicipalIncidentReporting.Api.Controllers;

[ApiController]
[Route("api/whatsapp")]
public class WhatsAppWebhookController : ControllerBase
{
    private readonly IWhatsAppWebhookService _whatsAppWebhookService;

    public WhatsAppWebhookController(IWhatsAppWebhookService whatsAppWebhookService)
    {
        _whatsAppWebhookService = whatsAppWebhookService;
    }

    [HttpPost("webhook")]
    [ProducesResponseType(typeof(WhatsAppWebhookResponse), StatusCodes.Status202Accepted)]
    public async Task<ActionResult<WhatsAppWebhookResponse>> Receive(
        [FromBody] WhatsAppWebhookRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _whatsAppWebhookService.ProcessAsync(request, cancellationToken);
        return Accepted(response);
    }
}
