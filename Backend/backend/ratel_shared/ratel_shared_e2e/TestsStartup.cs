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

using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using ratel_shared_auxiliary.Services.Abstract;
using ratel_shared_e2e;
using ratel_shared_e2e.CustomImplementations;

[assembly: HostingStartup(typeof(TestsStartup))]

namespace ratel_shared_e2e;

/// <summary>
/// When tests starts it register some testing code on DI
/// </summary>
public class TestsStartup : IHostingStartup
{
    public void Configure(IWebHostBuilder builder)
    {
        builder.ConfigureServices
        (
            services =>
            {
                services.AddHttpContextAccessor();
                services.AddSingleton<ITimeProvider, TestTimeProvider>();
            }
        ); 
    }
}