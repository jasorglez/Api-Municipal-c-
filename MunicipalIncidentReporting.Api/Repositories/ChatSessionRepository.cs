using Microsoft.EntityFrameworkCore;
using MunicipalIncidentReporting.Api.DbContext;
using MunicipalIncidentReporting.Api.Entities;

namespace MunicipalIncidentReporting.Api.Repositories;

public class ChatSessionRepository : IChatSessionRepository
{
    private readonly MunicipalIncidentReportingDbContext _dbContext;

    public ChatSessionRepository(MunicipalIncidentReportingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ChatSession?> GetByPhoneNumberAsync(
        string phoneNumber,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.ChatSessions
            .FirstOrDefaultAsync(session => session.PhoneNumber == phoneNumber, cancellationToken);
    }

    public async Task<ChatSession> AddAsync(ChatSession session, CancellationToken cancellationToken = default)
    {
        _dbContext.ChatSessions.Add(session);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return session;
    }

    public async Task UpdateAsync(ChatSession session, CancellationToken cancellationToken = default)
    {
        _dbContext.ChatSessions.Update(session);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
