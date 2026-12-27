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

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ratel_backend_creatures_dtos.Sessions.Codecs.Abstract;
using ratel_backend_creatures_dtos.Sessions.Enums;

namespace ratel_backend_creatures_dtos.Sessions.Codecs.Implementations;

/// <summary>
/// Extension to work with sessions termination result
/// </summary>
public class TerminateSessionsResultCodec : ITerminateSessionResultCodec
{
    /// <summary>
    /// Problem with this URL is being returned when some validations failed during sessions termination
    /// </summary>
    private const string ValidationFailedProblemType = "https://ratel.chat/problems/session/terminate/failed-validation";
    
    /// <summary>
    /// Fields, on what validation may fail
    /// </summary>
    private enum FieldName
    {
        SessionsIds
    }
    
    /// <summary>
    /// Possible validation errors, independent of fields
    /// </summary>
    private enum ValidationError
    {
        IsEmpty,
        IsWrong
    }
    
    /// <summary>
    /// Machine-readable fields names for validation
    /// </summary>
    private static readonly Dictionary<FieldName, string> _fieldsNames = new ()
    {
        [FieldName.SessionsIds] = "sessions_ids",
    };
    
    /// <summary>
    /// Machine-readable validation errors
    /// </summary>
    private static readonly Dictionary<ValidationError, string> _validationErrors = new ()
    {
        [ValidationError.IsEmpty] = "is_empty",
        [ValidationError.IsWrong] = "is_wrong"
    };
    
    /// <summary>
    /// Fields names, related to errors
    /// </summary>
    private static readonly Dictionary<SessionsTerminationError, string> _errorsToFieldsNames = new ()
    {
        [SessionsTerminationError.EmptySessionId] = _fieldsNames[FieldName.SessionsIds],
        [SessionsTerminationError.InvalidSessionId] = _fieldsNames[FieldName.SessionsIds]
    };
    
    /// <summary>
    /// Descriptions, related to errors
    /// </summary>
    private static readonly Dictionary<SessionsTerminationError, string> _errorsToDescriptions = new ()
    {
        [SessionsTerminationError.EmptySessionId] = _validationErrors[ValidationError.IsEmpty],
        [SessionsTerminationError.InvalidSessionId] = _validationErrors[ValidationError.IsWrong]
    };
    
    /// <summary>
    /// Sessions termination result to action result
    /// </summary>
    public IActionResult ToActionResult
    (
        ControllerBase controller,
        IReadOnlySet<SessionsTerminationError> errors
    )
    {
        ArgumentNullException.ThrowIfNull(errors);

        if (!errors.Any())
        {
            return controller.Ok();
        }

        if (errors.Contains(SessionsTerminationError.InvalidSessionId))
        {
            return controller.UnprocessableEntity
            (
                new ValidationProblemDetails
                (
                    errors
                        .GroupBy
                        (
                            e => _errorsToFieldsNames[e]
                        )
                        .ToDictionary
                        (
                            e => e.Key,
                            e => e.Select
                                (
                                    e => _errorsToDescriptions[e]
                                )
                                .ToArray()
                        )
                )
                {
                    Status = StatusCodes.Status422UnprocessableEntity,
                    Title = "Sessions termination failed",
                    Type = ValidationFailedProblemType
                }
            );
        }
        
        throw new NotImplementedException("Bug in code, probably new error code was added, but not processed");
    }
}