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

namespace ratel_backend_creatures_dtos.Sessions.Enums;

/// <summary>
/// This errors can happen during sessions termination
/// </summary>
public enum SessionsTerminationError
{
    /// <summary>
    /// At least one session ID in list is empty
    /// </summary>
    EmptySessionId,
    
    /// <summary>
    /// Some sessions, provided in List mode weren't found or not belong to requesting creature or not open
    /// </summary>
    InvalidSessionId,
    
    /// <summary>
    /// Sessions IDs list required for given mode
    /// </summary>
    SessionsIdsListIsEmpty
}