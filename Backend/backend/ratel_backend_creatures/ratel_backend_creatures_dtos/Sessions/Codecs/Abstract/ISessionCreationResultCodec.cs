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

using Microsoft.AspNetCore.Mvc;
using ratel_backend_creatures_dtos.Sessions.Enums;

namespace ratel_backend_creatures_dtos.Sessions.Codecs.Abstract;

/// <summary>
/// Use it to generate and parse session creation results
/// </summary>
public interface ISessionCreationResultCodec
{
    /// <summary>
    /// Convert response to action result
    /// </summary>
    /// <param name="controller">Controller</param>
    /// <param name="errors">Session creation errors list</param>
    /// <param name="refreshToken">Refresh token</param>
    /// <param name="accessToken">Access token</param>
    /// <param name="accessTokenValidTill">Access token expiration time</param>
    /// <returns>Response</returns>
    IActionResult ToActionResult
    (
        ControllerBase controller,
        IReadOnlySet<SessionCreationError> errors,
        string? refreshToken,
        string? accessToken,
        DateTime? accessTokenValidTill
    );

    /// <summary>
    /// Parse response
    /// </summary>
    /// <param name="response">Response</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// Tuple with next items:
    /// - session creation errors list
    /// - refresh token
    /// - access token
    /// - access token expiration time
    /// </returns>
    Task
    <
        (
            IReadOnlySet<SessionCreationError> errors,
            string? refreshToken,
            string? accessToken,
            DateTime? accessTokenExpiration
        )
    > ToSessionCreationResultAsync
    (
        HttpResponseMessage response,
        CancellationToken cancellationToken = default
    );
}