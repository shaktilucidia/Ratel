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
/// Session termination mode
/// </summary>
public enum SessionsTerminationMode
{
    /// <summary>
    /// Terminate current session (use it for logout)
    /// </summary>
    Current = 0,
    
    /// <summary>
    /// Terminate all sessions except this one 
    /// </summary>
    AllExceptCurrent = 1,
    
    /// <summary>
    /// Terminate all sessions
    /// </summary>
    All = 2,
    
    /// <summary>
    /// Terminate given list of sessions
    /// </summary>
    List = 3
}