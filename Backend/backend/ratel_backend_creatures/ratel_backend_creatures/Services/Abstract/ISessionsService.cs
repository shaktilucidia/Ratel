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

using System.Net;
using ratel_backend_creatures_dtos.Sessions.Enums;

namespace ratel_backend_creatures.Services.Abstract;

/// <summary>
/// Service to work with sessions
/// </summary>
public interface ISessionsService
{
    /// <summary>
    /// Create session
    /// </summary>
    /// <param name="login">Login</param>
    /// <param name="password">Password</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <param name="source">Session creation request came from this address</param>
    /// <param name="deviceInfo">This device is trying to create a session</param>
    /// <returns>Tuple with errors, refresh token, access token and access token lifetime
    /// Tokens and lifetime aren't null only if there are no errors</returns>
    Task
    <
        (
            IReadOnlySet<SessionCreationError> errors,
            string? refreshToken,
            string? accessToken,
            DateTime? accessTokenExpiration
        )
    > CreateAsync
    (
        string login,
        string password,
        IPAddress source,
        string deviceInfo,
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
    /// <returns>Collection with sessions information</returns>
    Task<IReadOnlyCollection
    <
        (
            Guid id,
            string name,
            bool isExpired,
            bool isRevoked,
            DateTime lastActivityTime,
            IPAddress lastActivitySource,
            string lastActivityDeviceInfo
        )
    >> ListSessionsForCreatureAsync
    (
        Guid creatureId,
        bool isListExpired = false,
        bool isListRevoked = false,
        CancellationToken cancellationToken = default
    );
    
    /// <summary>
    /// Refresh session tokens
    /// </summary>
    /// <param name="sessionId">Refresh tokens in this session</param>
    /// <param name="refreshToken">Refresh token to use</param>
    /// <param name="source">Tokens refresh request came from this address</param>
    /// <param name="deviceInfo">This device is trying to refresh tokens</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Errors list and new tokens in case of success</returns>
    Task
    <
    (
        IReadOnlySet<RefreshAccessTokenError> errors,
        string? refreshToken,
        string? accessToken,
        DateTime? accessTokenExpiration
    )
    > RefreshTokensAsync
    (
        Guid sessionId,
        string refreshToken,
        IPAddress source,
        string deviceInfo,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Terminate some sessions for given creature
    /// </summary>
    /// <param name="creatureId">Creature</param>
    /// <param name="currentSessionId">Current session ID</param>
    /// <param name="mode">Sessions termination mode</param>
    /// <param name="sessionsIds">Sessions IDs list (for SessionsTerminationMode.List, keep null for other modes)</param>
    /// <param name="source">Sessions termination request came from this address</param>
    /// <param name="deviceInfo">This device is trying to terminate sessions</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Errors list (empty if everything is OK)</returns>
    Task<IReadOnlySet<SessionsTerminationError>> TerminateSessionsAsync
    (
        Guid creatureId,
        Guid currentSessionId,
        SessionsTerminationMode mode,
        IReadOnlySet<Guid>? sessionsIds,
        IPAddress source,
        string deviceInfo,
        CancellationToken cancellationToken = default
    );
}