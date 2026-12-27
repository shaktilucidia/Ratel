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
using Shouldly;

namespace ratel_shared_e2e.Helpers;

/// <summary>
/// Put exceptions-related code for E2E here
/// </summary>
public static class ExceptionsHelper
{
    /// <summary>
    /// Run task and expect HTTP error code
    /// </summary>
    /// <param name="task">Task to run</param>
    /// <param name="code">Error code to expect</param>
    public static async Task RunAndExpectHttpError
    (
        this Task task,
        HttpStatusCode code
    )
    {
        var exception = await task.ShouldThrowAsync<HttpRequestException>();
                
        exception.StatusCode.ShouldBe(code);
    }
}