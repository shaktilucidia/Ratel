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

namespace ratel_backend_creatures_client.Services.Abstract;

/// <summary>
/// Client to work with sessions
/// </summary>
public interface ISessionsClient
{
    /// <summary>
    /// Create session
    /// </summary>
    /// <param name="login">Creature login</param>
    /// <param name="password">Creature password</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// Tuple with errors, refresh token, access token and access token lifetime
    /// Tokens and lifetime aren't null only if there are no errors
    /// </returns>
    Task
    <
        (
            IReadOnlySet<SessionCreationError> errors,
            string? refreshToken,
            string? accessToken,
            DateTime? accessTokenExpiration
        )
    > CreateSessionAsync
    (
        string login,
        string password,
        CancellationToken cancellationToken = default
    );
    
    /// <summary>
    /// Get current session info
    /// </summary>
    /// <returns>
    /// Tuple with information on current session: creature ID, session ID, session valid till and access token
    /// expiration time
    /// </returns>
    Task
    <
        (
            Guid creatureId,
            Guid sessionId,
            DateTime sessionValidTill,
            DateTime accessTokenValidTill
        )
    > GetCurrentSessionInfoAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// List creature's sessions
    /// </summary>
    /// <param name="isListExpired">True to include expired sessions</param>
    /// <param name="isListRevoked">True to include revoked sessions</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// Tuple with sessions list for given creature. Each list element contains next items:
    /// - session ID
    /// - session name
    /// - is expired
    /// - is revoked
    /// - last activity time
    /// - last activity source
    /// - last activity device info (like useragent)
    /// </returns>
    Task
    <
        IReadOnlyCollection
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
        >
    > ListCreatureSessionsAsync
    (
        bool isListExpired = false,
        bool isListRevoked = false,
        CancellationToken cancellationToken = default
    );
}