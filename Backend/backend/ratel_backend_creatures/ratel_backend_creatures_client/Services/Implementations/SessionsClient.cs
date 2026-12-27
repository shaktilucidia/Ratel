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
using System.Text.Json;
using ratel_backend_creatures_client.Services.Abstract;
using ratel_backend_creatures_dtos.Sessions.Codecs;
using ratel_backend_creatures_dtos.Sessions.Codecs.Abstract;
using ratel_backend_creatures_dtos.Sessions.DTOs;
using ratel_backend_creatures_dtos.Sessions.Enums;
using ratel_backend_creatures_dtos.Sessions.Extensions;
using ratel_backend_creatures_dtos.Sessions.Requests;
using ratel_backend_creatures_dtos.Sessions.Responses;
using ratel_shared_auxiliary.Services.Abstract;

namespace ratel_backend_creatures_client.Services.Implementations;

public class SessionsClient
(
    HttpClient httpClient,
    IJsonSerializer jsonSerializer,
    ISessionCreationResultCodec sessionCreationResultCodec
) : ISessionsClient
{
    public async Task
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
        CancellationToken cancellationToken
    )
    {
        using var response = await httpClient
            .PostAsJsonAsync
            (
                $"creatures/sessions/create",
                new CreateSessionRequest()
                {
                    CreateSessionData = new CreateSessionRequestDto()
                    {
                        Login = login,
                        Password = password
                    }
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        
        // Non-successful status codes are handled in ToSessionCreationResultAsync()
        return await sessionCreationResultCodec.ToSessionCreationResultAsync(response, cancellationToken);
    }

    public async Task
    <
        (
            Guid creatureId,
            Guid sessionId,
            DateTime sessionValidTill,
            DateTime accessTokenValidTill
        )
    > GetCurrentSessionInfoAsync(CancellationToken cancellationToken)
    {
        using var response = await httpClient
            .GetAsync
            (
                $"creatures/sessions/info",
                cancellationToken
            )
            .ConfigureAwait(false);
        
        response.EnsureSuccessStatusCode();

        var info = (await jsonSerializer.ReadAndDeserializeAsync<SessionInfoResponse>(response.Content, cancellationToken))
            !.SessionInfo;

        return
        (
            info.CreatureId,
            info.SessionId,
            info.SessionValidTill,
            info.AccessTokenValidTill
        );
    }

    public async Task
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
        bool isListExpired,
        bool isListRevoked,
        CancellationToken cancellationToken
    )
    {
        using var response = await httpClient
            .PostAsJsonAsync
            (
                $"creatures/sessions/list",
                new ListSessionsRequest()
                {
                    Parameters = new ListSessionsRequestDto()
                    {
                        IsListExpired = isListExpired,
                        IsListRevoked = isListRevoked
                    }
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        
        response.EnsureSuccessStatusCode();

        return 
            (await jsonSerializer.ReadAndDeserializeAsync<ListSessionsResponse>(response.Content, cancellationToken))
            !.Sessions
            .Select
            (
                s
                =>
                (
                    s.Id,
                    s.Name,
                    s.IsExpired,
                    s.IsRevoked,
                    s.LastActivityTime,
                    s.LastActivitySource,
                    s.LastActivityDeviceInfo
                )
            )
            .ToList();
    }
}