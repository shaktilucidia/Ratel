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
/// Use it to generate and parse refresh access token result
/// </summary>
public interface IRefreshAccessTokenResultCodec
{
    /// <summary>
    /// Convert response to action result
    /// </summary>
    /// <param name="controller">Controller</param>
    /// <param name="errors">Tokens refresh errors</param>
    /// <param name="refreshToken">Refresh token</param>
    /// <param name="accessToken">Access token</param>
    /// <param name="accessTokenValidTill">Access token expiration time</param>
    /// <returns>Response</returns>
    IActionResult ToActionResult
    (
        ControllerBase controller,
        IReadOnlySet<RefreshAccessTokenError> errors,
        string? refreshToken,
        string? accessToken,
        DateTime? accessTokenValidTill
    );
}