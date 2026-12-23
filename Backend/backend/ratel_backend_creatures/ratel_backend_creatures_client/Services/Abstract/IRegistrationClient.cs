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

using ratel_backend_creatures_dtos.Registration.Enums;

namespace ratel_backend_creatures_client.Services.Abstract;

/// <summary>
/// Client to work with creatures registration
/// </summary>
public interface IRegistrationClient
{
    /// <summary>
    /// Checks is login available
    /// </summary>
    /// <param name="login">Desired login</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if available</returns>
    Task<bool> IsLoginAvailableAsync
    (
        string login,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Register a creature
    /// </summary>
    /// <param name="login">Login</param>
    /// <param name="password">Password</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Registration errors or empty set if registration is successful</returns>
    Task<IReadOnlySet<RegistrationError>> RegisterAsync
    (
        string login,
        string password,
        CancellationToken cancellationToken = default
    );
}
