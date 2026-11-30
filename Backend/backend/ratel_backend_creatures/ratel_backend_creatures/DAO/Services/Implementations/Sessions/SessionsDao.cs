// Ratel - Opensource federated messenger
// Copyright (C) 2026 Shakti Lucidia
// 
// This program is free software: you can redistribute it and/or modify
// it under the terms of the GNU Affero General Public License as
// published by the Free Software Foundation, either version 3 of the
// License, or (at your option) any later version.
// 
// This program is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU Affero General Public License for more details.
// 
// You should have received a copy of the GNU Affero General Public License
// along with this program.  If not, see <https://www.gnu.org/licenses/>.

using Microsoft.EntityFrameworkCore;
using ratel_backend_creatures.DAO.Contexts;
using ratel_backend_creatures.DAO.Models.Sessions;
using ratel_backend_creatures.DAO.Services.Abstract;
using ratel_backend_creatures.DAO.Services.Implementations.Sessions.Validators;
using ratel_backend_creatures.Enums.Sessions;
using ratel_shared_auxiliary.Services.Abstract;
using ratel_shared_auxiliary.Validators;

namespace ratel_backend_creatures.DAO.Services.Implementations.Sessions;

public class SessionsDao
(
    MainDbContext dbContext,
    ITimeProvider timeProvider
) : ISessionsDao
{
    public Task CreateSessionAsync
    (
        CreatureSessionDbo session,
        CancellationToken cancellationToken
    )
    {
        SessionsValidator.ValidateFreshSession(session);

        dbContext.CreatureSessions.Add(session);

        return dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task
    <
        (
            bool isRevoked,
            DateTime lastActivityTime
        )?
    > GetSessionInfoAsync
    (
        Guid creatureId,
        Guid sessionId,
        CancellationToken cancellationToken
    )
    {
        GuidsValidator.MustBeNonEmpty(creatureId);
        GuidsValidator.MustBeNonEmpty(sessionId);
        
        return dbContext
            .CreatureSessions
            .Where
            (
                s => s.CreatureId == creatureId && s.Id == sessionId
            )
            .Select
            (
                s => new Tuple<bool, DateTime>
                (
                    s.Events.Any(e => e.Type == SessionEventType.Revoked),
                    s.Events.Max(e => e.OccurredAt)
                )
            )
            .SingleOrDefaultAsync(cancellationToken)
            .ContinueWith(t => t.Result?.ToValueTuple(), cancellationToken);
    }

    public async Task<IReadOnlyCollection<CreatureSessionDbo>> ListSessionsForCreatureAsync
    (
        Guid creatureId,
        bool isListExpired,
        bool isListRevoked,
        CancellationToken cancellationToken
    )
    {
        GuidsValidator.MustBeNonEmpty(creatureId);

        var now = timeProvider.GetNow();

        var query = dbContext
            .CreatureSessions
            .Include(s => s.Events)
            .Include(s => s.RefreshTokens)
            .Where
            (
                s => s.CreatureId == creatureId
            );

        if (!isListExpired)
        {
            query = query.Where
            (
                s
                =>
                s
                    .Events
                    .Max(e => e.OccurredAt)
                    .AddDays(Constants.Sessions.SessionLifetime) > now
            );
        }
        
        if (!isListRevoked)
        {
            query = query.Where
            (
                s
                =>
                s
                    .Events
                    .All(e => e.Type != SessionEventType.Revoked));
        }
        
        return
        (
            await query
            .ToListAsync(cancellationToken)
        )
        .AsReadOnly();
    }

    public Task<Guid?> GetCreatureIdBySessionAndRefreshTokenAsync
    (
        Guid sessionId,
        string refreshTokenHash,
        CancellationToken cancellationToken
    )
    {
        GuidsValidator.MustBeNonEmpty(sessionId);
        ArgumentException.ThrowIfNullOrWhiteSpace(refreshTokenHash);

        return dbContext
            .CreatureSessions
            .Where(s => s.Id == sessionId)
            .Where(s => s.RefreshTokens.Any(rt => rt.Hash.Equals(refreshTokenHash)))
            .SingleOrDefaultAsync(cancellationToken)
            .ContinueWith(t => t.Result?.CreatureId, cancellationToken);
    }

    public Task MarkRefreshTokenAsUsedAsync
    (
        Guid sessionId,
        string refreshTokenHash,
        CancellationToken cancellationToken
    )
    {
        GuidsValidator.MustBeNonEmpty(sessionId);
        ArgumentException.ThrowIfNullOrWhiteSpace(refreshTokenHash);

        return dbContext
            .CreatureSessions
            .Include(s => s.RefreshTokens)
            .Where(s => s.Id == sessionId)
            .SelectMany(s => s.RefreshTokens)
            .Where(rt => rt.Hash.Equals(refreshTokenHash))
            .ExecuteUpdateAsync
            (
                s
                =>
                {
                    s.SetProperty(rt => rt.UsedAt, timeProvider.GetNow());
                },
                cancellationToken
            );
    }

    public Task AddEventToSessionAsync
    (
        Guid sessionId,
        SessionEventDbo sessionEvent,
        CancellationToken cancellationToken)
    {
        GuidsValidator.MustBeNonEmpty(sessionId);
        ArgumentNullException.ThrowIfNull(sessionEvent);
        
        sessionEvent.ValidateAgainstSession(sessionId);
        
        dbContext
            .CreatureSessions
            .Include(s => s.Events)
            .Single(cs => cs.Id == sessionId)
            .Events
            .Add(sessionEvent);
        
        return dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task AddRefreshTokenToSessionAsync
    (
        Guid sessionId,
        SessionRefreshTokenDbo sessionRefreshToken,
        CancellationToken cancellationToken
    )
    {
        GuidsValidator.MustBeNonEmpty(sessionId);
        ArgumentNullException.ThrowIfNull(sessionRefreshToken);
        
        sessionRefreshToken.ValidateRefreshTokenAgainstSession(sessionId);
        
        dbContext
            .CreatureSessions
            .Include(s => s.RefreshTokens)
            .Single(cs => cs.Id == sessionId)
            .RefreshTokens
            .Add(sessionRefreshToken);
        
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}