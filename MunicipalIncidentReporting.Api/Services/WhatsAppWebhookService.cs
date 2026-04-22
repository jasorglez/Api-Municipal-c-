using MunicipalIncidentReporting.Api.DTOs;
using MunicipalIncidentReporting.Api.Entities;
using MunicipalIncidentReporting.Api.Repositories;

namespace MunicipalIncidentReporting.Api.Services;

public class WhatsAppWebhookService : IWhatsAppWebhookService
{
    private readonly IChatSessionRepository _chatSessionRepository;
    private readonly ICitizenReportService _citizenReportService;

    public WhatsAppWebhookService(
        IChatSessionRepository chatSessionRepository,
        ICitizenReportService citizenReportService)
    {
        _chatSessionRepository = chatSessionRepository;
        _citizenReportService = citizenReportService;
    }

    public async Task<WhatsAppWebhookResponse> ProcessAsync(
        WhatsAppWebhookRequest request,
        CancellationToken cancellationToken = default)
    {
        var phoneNumber = request.PhoneNumber.Trim();
        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            return CreateResponse(string.Empty, string.Empty, "PhoneNumber is required.");
        }

        var session = await _chatSessionRepository.GetByPhoneNumberAsync(phoneNumber, cancellationToken)
            ?? await CreateSessionAsync(request, cancellationToken);

        if (session.CurrentStep == WhatsAppConversationStep.Completed)
        {
            session.CurrentStep = WhatsAppConversationStep.AwaitingDescription;
            session.TempDescription = string.Empty;
            session.TempImageUrl = string.Empty;
            session.TempAddress = string.Empty;
            session.TempLatitude = null;
            session.TempLongitude = null;
            session.UpdatedAt = DateTime.UtcNow;
            await _chatSessionRepository.UpdateAsync(session, cancellationToken);
        }

        return session.CurrentStep switch
        {
            WhatsAppConversationStep.AwaitingDescription => await HandleDescriptionStepAsync(session, request, cancellationToken),
            WhatsAppConversationStep.AwaitingImage => await HandleImageStepAsync(session, request, cancellationToken),
            WhatsAppConversationStep.AwaitingLocation => await HandleLocationStepAsync(session, request, cancellationToken),
            _ => CreateResponse(phoneNumber, session.CurrentStep, "Conversation state is invalid. Please start again by sending the incident description.")
        };
    }

    private async Task<ChatSession> CreateSessionAsync(
        WhatsAppWebhookRequest request,
        CancellationToken cancellationToken)
    {
        var session = new ChatSession
        {
            PhoneNumber = request.PhoneNumber.Trim(),
            CurrentStep = WhatsAppConversationStep.AwaitingDescription,
            TempDescription = string.Empty,
            TempImageUrl = string.Empty,
            TempAddress = string.Empty,
            TempLatitude = null,
            TempLongitude = null,
            UpdatedAt = DateTime.UtcNow
        };

        return await _chatSessionRepository.AddAsync(session, cancellationToken);
    }

    private async Task<WhatsAppWebhookResponse> HandleDescriptionStepAsync(
        ChatSession session,
        WhatsAppWebhookRequest request,
        CancellationToken cancellationToken)
    {
        var description = request.MessageText?.Trim();
        if (string.IsNullOrWhiteSpace(description))
        {
            return CreateResponse(
                session.PhoneNumber,
                session.CurrentStep,
                "Please describe the issue you want to report.");
        }

        session.TempDescription = description;
        session.CurrentStep = WhatsAppConversationStep.AwaitingImage;
        session.UpdatedAt = DateTime.UtcNow;
        await _chatSessionRepository.UpdateAsync(session, cancellationToken);

        return CreateResponse(
            session.PhoneNumber,
            session.CurrentStep,
            "Description received. Please send an image of the issue.");
    }

    private async Task<WhatsAppWebhookResponse> HandleImageStepAsync(
        ChatSession session,
        WhatsAppWebhookRequest request,
        CancellationToken cancellationToken)
    {
        var imageUrl = request.ImageUrl?.Trim();
        if (string.IsNullOrWhiteSpace(imageUrl))
        {
            return CreateResponse(
                session.PhoneNumber,
                session.CurrentStep,
                "Please send an image before continuing.");
        }

        session.TempImageUrl = imageUrl;
        session.CurrentStep = WhatsAppConversationStep.AwaitingLocation;
        session.UpdatedAt = DateTime.UtcNow;
        await _chatSessionRepository.UpdateAsync(session, cancellationToken);

        return CreateResponse(
            session.PhoneNumber,
            session.CurrentStep,
            "Image received. Now send the location or share your current location.");
    }

    private async Task<WhatsAppWebhookResponse> HandleLocationStepAsync(
        ChatSession session,
        WhatsAppWebhookRequest request,
        CancellationToken cancellationToken)
    {
        var hasCoordinates = request.Latitude.HasValue && request.Longitude.HasValue;
        if (!hasCoordinates)
        {
            return CreateResponse(
                session.PhoneNumber,
                session.CurrentStep,
                "Please share the map location to finish the report.");
        }

        session.TempAddress = string.IsNullOrWhiteSpace(request.Address)
            ? string.Empty
            : request.Address.Trim();
        session.TempLatitude = request.Latitude;
        session.TempLongitude = request.Longitude;
        session.UpdatedAt = DateTime.UtcNow;

        var report = await _citizenReportService.CreateAsync(
            new CreateCitizenReportRequest
            {
                CitizenName = string.IsNullOrWhiteSpace(request.CitizenName)
                    ? "WhatsApp Citizen"
                    : request.CitizenName.Trim(),
                PhoneNumber = session.PhoneNumber,
                Description = session.TempDescription,
                Category = "WhatsApp",
                Address = string.IsNullOrWhiteSpace(session.TempAddress)
                    ? "Location shared from WhatsApp"
                    : session.TempAddress,
                Latitude = session.TempLatitude,
                Longitude = session.TempLongitude,
                Images =
                [
                    new CreateReportImageRequest
                    {
                        FileName = BuildImageFileName(session.PhoneNumber),
                        ContentType = string.IsNullOrWhiteSpace(request.ImageContentType)
                            ? "image/jpeg"
                            : request.ImageContentType.Trim(),
                        Url = session.TempImageUrl
                    }
                ]
            },
            cancellationToken);

        session.CurrentStep = WhatsAppConversationStep.Completed;
        session.TempDescription = string.Empty;
        session.TempImageUrl = string.Empty;
        session.TempAddress = string.Empty;
        session.TempLatitude = null;
        session.TempLongitude = null;
        session.UpdatedAt = DateTime.UtcNow;
        await _chatSessionRepository.UpdateAsync(session, cancellationToken);

        return CreateResponse(
            session.PhoneNumber,
            session.CurrentStep,
            $"Your report has been saved successfully. Your folio number is {report.Folio}.",
            report.Folio);
    }

    private static string BuildImageFileName(string phoneNumber)
    {
        var normalizedPhone = phoneNumber.Replace("+", string.Empty);
        return $"whatsapp-{normalizedPhone}-{DateTime.UtcNow:yyyyMMddHHmmss}.jpg";
    }

    private static WhatsAppWebhookResponse CreateResponse(
        string phoneNumber,
        string step,
        string message,
        string? folio = null)
    {
        return new WhatsAppWebhookResponse
        {
            PhoneNumber = phoneNumber,
            CurrentStep = step,
            Message = message,
            Folio = folio,
            ReceivedAtUtc = DateTime.UtcNow
        };
    }
}
