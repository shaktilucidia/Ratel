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

using ratel_backend_creatures_client.Services.Abstract;

namespace ratel_shared_e2e.Sessions.Abstract;

/// <summary>
/// Creature's session
/// </summary>
public interface ICreatureSession
{
    #region Creatures clients
    
        /// <summary>
        /// Client to register creatures
        /// </summary>
        IRegistrationClient RegistrationClient { get; }
        
        /// <summary>
        /// Client to work with creatures
        /// </summary>
        ICreaturesClient CreaturesClient { get; }
        
        /// <summary>
        /// Client to work with creatures' roles
        /// </summary>
        IRolesClient RolesClient { get; }
        
        /// <summary>
        /// Client to work with sessions
        /// </summary>
        ISessionsClient SessionsClient { get; }
    
    #endregion
}