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
using ratel_backend_creatures_dtos.Registration.Enums;

namespace ratel_backend_creatures_dtos.Registration.Codecs.Abstract;

/// <summary>
/// Use it to generate and parse registration result
/// </summary>
public interface IRegistrationResultCodec
{
    /// <summary>
    /// Convert response to action result
    /// </summary>
    /// <param name="controller"></param>
    /// <param name="errors"></param>
    /// <returns>Response</returns>
    IActionResult ToActionResult
    (
        ControllerBase controller,
        IReadOnlySet<RegistrationError> errors
    );

    /// <summary>
    /// Parse response to registration result
    /// </summary>
    /// <param name="response">Response</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Registration errors set</returns>
    Task<IReadOnlySet<RegistrationError>> ToRegistrationResultAsync
    (
        HttpResponseMessage response,
        CancellationToken cancellationToken = default
    );
}