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

using System.Text.Json.Serialization;
using ratel_backend_creatures_dtos.Sessions.Enums;

namespace ratel_backend_creatures_dtos.Sessions.DTOs;

/// <summary>
/// DTO with information about what sessions to terminate
/// </summary>
public class TerminateSessionsRequestDto
{
    /// <summary>
    /// Mode (what to terminate)
    /// </summary>
    [JsonPropertyOrder(0)]
    [JsonPropertyName("mode")]
    public required SessionsTerminationMode Mode { get; set; }

    /// <summary>
    /// What sessions to terminate. Have to be null for all except of List, have to be non-null non-empty for
    /// List mode
    /// </summary>
    [JsonPropertyOrder(1)]
    [JsonPropertyName("sessions_ids")]
    public IReadOnlySet<Guid>? SessionsIds { get; set; }
}