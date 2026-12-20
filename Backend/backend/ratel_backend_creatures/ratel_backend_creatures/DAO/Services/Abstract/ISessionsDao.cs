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

using ratel_backend_creatures.DAO.Models.Sessions;

namespace ratel_backend_creatures.DAO.Services.Abstract;

/// <summary>
/// DAO to work with sessions and their components
/// </summary>
public interface ISessionsDao
{
    /// <summary>
    /// Create new session
    /// </summary>
    /// <param name="session">Session to create</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task CreateSessionAsync
    (
        CreatureSessionDbo session,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get session information (use it during access token validity check)
    /// </summary>
    /// <param name="creatureId">Creature ID</param>
    /// <param name="sessionId">Session ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// Null if session is not found
    /// First parameter - true if session revoked
    /// Second parameter - DateTime of last activity in session
    /// </returns>
    Task
    <
        (
            bool isRevoked,
            DateTime lastActivityTime
        )?
    > GetSessionInfoAsync
    (
        Guid creatureId,
        Guid sessionId,
        CancellationToken cancellationToken = default
    );
    
    /// <summary>
    /// List sessions for creature
    /// </summary>
    /// <param name="creatureId">Creature ID</param>
    /// <param name="isListExpired">True if it is needed to list expired sessions</param>
    /// <param name="isListRevoked">Ture if it is needed to list revoked sessions</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Collection with sessions</returns>
    Task<IReadOnlyCollection<CreatureSessionDbo>> ListSessionsForCreatureAsync
    (
        Guid creatureId,
        bool isListExpired = false,
        bool isListRevoked = false,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Gets creature ID by session ID and refresh token
    /// Intentionally doesn't check for session expiration/revokation/if token was used and so on
    /// </summary>
    /// <param name="sessionId">Session ID</param>
    /// <param name="refreshTokenHash">Refresh token hash</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Creature ID or null if not found</returns>
    Task<Guid?> GetCreatureIdBySessionAndRefreshTokenAsync
    (
        Guid sessionId,
        string refreshTokenHash,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Marks refresh token as used, using time, got from ITimeProvider
    /// </summary>
    /// <param name="sessionId">Session ID</param>
    /// <param name="refreshTokenHash">Refresh token hash</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task MarkRefreshTokenAsUsedAsync
    (
        Guid sessionId,
        string refreshTokenHash,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Add new event to session
    /// </summary>
    /// <param name="sessionId">Add event to this session</param>
    /// <param name="sessionEvent">Event to add</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task AddEventToSessionAsync
    (
        Guid sessionId,
        SessionEventDbo sessionEvent,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Add refresh token to session
    /// </summary>
    /// <param name="sessionId">Add token to this session</param>
    /// <param name="sessionRefreshToken">Token to add</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task AddRefreshTokenToSessionAsync
    (
        Guid sessionId,
        SessionRefreshTokenDbo sessionRefreshToken,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get all open sessions IDs for creature
    /// </summary>
    /// <param name="creatureId">Creature ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Open sessions IDs</returns>
    Task<IReadOnlySet<Guid>> GetAllOpenSessionsIdsForCreatureAsync
    (
        Guid creatureId,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns true if all provided sessions belong to given creature and open
    /// </summary>
    /// <param name="creatureId">Creature ID</param>
    /// <param name="sessionsIds">Sessions IDs</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if all given sessions are open and belong to given creature</returns>
    Task<bool> AreSessionsOpenAndBelongsToCreatureAsync
    (
        Guid creatureId,
        IReadOnlySet<Guid> sessionsIds,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Mass revoke sessions. Sessions may belong to different creatures
    /// </summary>
    /// <param name="sessionEvents">What events to add</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task MassAddSessionsEventsAsync
    (
        IReadOnlySet<SessionEventDbo> sessionEvents,
        CancellationToken cancellationToken = default
    );
}