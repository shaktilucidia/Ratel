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

using System.Globalization;
using Microsoft.AspNetCore.Http;
using ratel_shared_auxiliary.Services.Abstract;

namespace ratel_shared_e2e.CustomImplementations;

/// <summary>
/// Time provider, taking current time from tests
/// </summary>
public class TestTimeProvider
(
    IHttpContextAccessor httpContextAccessor
) : ITimeProvider
{
    /// <summary>
    /// Set this header to override backend times
    /// </summary>
    public const string HeaderName = "X-E2E-Now-Time";
    
    public DateTime GetNow()
    {
        var nowTime = httpContextAccessor
            .HttpContext?
            .Request
            .Headers[HeaderName]
            .ToString();

        return string.IsNullOrEmpty(nowTime)
            ? DateTime.UtcNow
            : DateTimeOffset.Parse(nowTime, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal).UtcDateTime;
    }
}