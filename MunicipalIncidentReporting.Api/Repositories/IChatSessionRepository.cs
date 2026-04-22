using MunicipalIncidentReporting.Api.Entities;

namespace MunicipalIncidentReporting.Api.Repositories;

public interface IChatSessionRepository
{
    Task<ChatSession?> GetByPhoneNumberAsync(string phoneNumber, CancellationToken cancellationToken = default);
    Task<ChatSession> AddAsync(ChatSession session, CancellationToken cancellationToken = default);
    Task UpdateAsync(ChatSession session, CancellationToken cancellationToken = default);
}
