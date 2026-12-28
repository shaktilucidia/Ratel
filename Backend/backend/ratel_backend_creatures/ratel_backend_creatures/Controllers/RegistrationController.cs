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

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ratel_backend_creatures_dtos.Registration.Codecs.Abstract;
using ratel_backend_creatures_dtos.Registration.Codecs.Implementations;
using ratel_backend_creatures_dtos.Registration.DTOs;
using ratel_backend_creatures_dtos.Registration.Requests;
using ratel_backend_creatures_dtos.Registration.Responses;
using ratel_backend_creatures.Services.Abstract;

namespace ratel_backend_creatures.Controllers;

/// <summary>
/// Controller, related to creatures registration
/// </summary>
[Route("registration")]
[ApiController]
public class RegistrationController
(
    IRegistrationService registrationService,
    IRegistrationResultCodec registrationResultCodec
) : ControllerBase
{
    /// <summary>
    /// Check is login available?
    /// </summary>
    [AllowAnonymous]
    [Route("is_login_available")]
    [HttpPost]
    public async Task<ActionResult<IsLoginAvailableResponse>> IsLoginAvailableAsync
    (
        [FromBody] IsLoginAvailableRequest request,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(request);

        return Ok
        (
            new IsLoginAvailableResponse()
            {
                AvailabilityData = new IsLoginAvailableResponseDto()
                {
                    IsAvailable = await registrationService.IsLoginAvailableAsync(request.LoginData.Login)
                }
            }
        );
    }

    /// <summary>
    /// Register a creature
    /// </summary>
    [AllowAnonymous]
    [Route("register")]
    [HttpPost]
    public async Task<IActionResult> RegisterAsync
    (
        [FromBody] CreatureRegistrationRequest request,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(request);

        return registrationResultCodec.ToActionResult
        (
            this,
            (
                await registrationService.RegisterAsync
                (
                    request.RegistrationData.Login,
                    request.RegistrationData.Password,
                    cancellationToken
                )
            )
            .Item1
        );
    }
}
