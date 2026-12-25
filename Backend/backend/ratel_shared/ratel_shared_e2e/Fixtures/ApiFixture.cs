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

using System.Net.Http.Headers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ratel_backend_creatures_client;
using ratel_shared_auxiliary.Helpers;
using ratel_shared_auxiliary.Models.Settings;
using ratel_shared_auxiliary.Services.Abstract;
using ratel_shared_e2e.Auxiliary;
using ratel_shared_e2e.Sessions.Abstract;

namespace ratel_shared_e2e.Fixtures;

/// <summary>
/// Clients and settings are here
/// </summary>
public sealed class ApiFixture : ApiFixtureBase
{
    #region Settings
    
        public AdministratorAccountSettings AdministratorAccountSettings => ServicesProvider.GetRequiredService<AdministratorAccountSettings>();
    
    #endregion
    
    #region Dependencies
    
        public ITimeProvider TimeProvider => ServicesProvider.GetRequiredService<ITimeProvider>();
    
    #endregion
    
    #region Unauthenticated session
    
        public ICreatureSession UnauthenticatedSession => LazyInitializer.EnsureInitialized
        (
            ref _unauthenticatedSession,
            () => UseSession()
        );
    
        private CreatureSession? _unauthenticatedSession;
    
    #endregion
    
    /// <summary>
    /// Make requests in this session
    /// </summary>
    /// <param name="accessToken">Creature's access token. If empty string then session will be non-authenticated</param>
    /// <returns>
    /// Session with set up clients
    /// </returns>
    public CreatureSession UseSession(string accessToken = "")
    {
        var services = new ServiceCollection();

        services.AddRatelBackendCreaturesClients
        (
            options
            =>
            {
                options.BaseUrl = Environment.GetEnvironmentVariable("E2E_BASE_URL")
                                  ??
                                  CommonSettings.BaseUrl
                                  ??
                                  throw new InvalidOperationException("E2E base URL is not configured");

                options.Timeout = CommonSettings.Timeout;
            }
        );

        services.ConfigureHttpClientDefaults
        (
            builder => builder.ConfigureHttpClient
            (
                client
                =>
                {
                    if (!string.IsNullOrWhiteSpace(accessToken))
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);    
                    }
                }
            )
        );

        return new CreatureSession(services.BuildServiceProvider());
    }

    protected override void ConfigureServices
    (
        IServiceCollection services,
        IConfiguration configuration
    )
    {
        #region Settings
        
            DiHelper.RegisterSettings<AdministratorAccountSettings>(services, configuration);
        
        #endregion

        #region Dependencies

        services.AddSingleton<ITimeProvider, ratel_shared_auxiliary.Services.Implementations.TimeProvider>();

        #endregion
    }

    public override async Task DisposeAsync()
    {
        if (_unauthenticatedSession is not null)
        {
            await _unauthenticatedSession.DisposeAsync().ConfigureAwait(false);
        }

        await base.DisposeAsync().ConfigureAwait(false);
    }
}
