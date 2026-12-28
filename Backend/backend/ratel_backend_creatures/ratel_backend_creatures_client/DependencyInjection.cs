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

using Microsoft.Extensions.DependencyInjection;
using ratel_backend_creatures_client.Models.Options;
using ratel_backend_creatures_client.Services.Abstract;
using ratel_backend_creatures_client.Services.Implementations;
using ratel_backend_creatures_dtos.Registration.Codecs.Abstract;
using ratel_backend_creatures_dtos.Registration.Codecs.Implementations;
using ratel_backend_creatures_dtos.Sessions.Codecs.Abstract;
using ratel_backend_creatures_dtos.Sessions.Codecs.Implementations;
using ratel_shared_auxiliary.Serializers.JSON;
using ratel_shared_auxiliary.Services.Abstract;
using ratel_shared_auxiliary.Services.Implementations;

namespace ratel_backend_creatures_client;

/// <summary>
/// Use it to set up dependency injection
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Call this to set up creatures clients DI
    /// </summary>
    public static IServiceCollection AddRatelBackendCreaturesClients
    (
        this IServiceCollection services,
        Action<ClientsOptions> configureClients
    )
    {
        #region Set up HTTP clients
        
        var clientsOptions = new ClientsOptions()
        {
            BaseUrl = string.Empty,
            Timeout = -1
        };
        
        #region Singletons
        
            services.AddSingleton<IJsonSerializer, CustomJsonSerializer>();
            services.AddSingleton(clientsOptions);
        
            #region Codecs

                services.AddSingleton<IRegistrationResultCodec, RegistrationResultCodec>();
            
                services.AddSingleton<ISessionCreationResultCodec, SessionCreationResultCodec>();
                services.AddSingleton<IRefreshAccessTokenResultCodec, RefreshAccessTokenResultCodec>();
                services.AddSingleton<ITerminateSessionResultCodec, TerminateSessionsResultCodec>();
        
            #endregion
        
        #endregion
        
        configureClients(clientsOptions);
        
        services.AddHttpClient<IRegistrationClient, RegistrationClient>
        (
            client => SetupHttpClient(client, clientsOptions)
        );
        
        services.AddHttpClient<ICreaturesClient, CreaturesClient>
        (
            client => SetupHttpClient(client, clientsOptions)
        );
        
        services.AddHttpClient<IRolesClient, RolesClient>
        (
            client => SetupHttpClient(client, clientsOptions)
        );
        
        services.AddHttpClient<ISessionsClient, SessionsClient>
        (
            client => SetupHttpClient(client, clientsOptions)
        );
        
        #endregion

        return services;
    }

    private static void SetupHttpClient
    (
        HttpClient client,
        ClientsOptions clientsOptions
    )
    {
        client.BaseAddress = new Uri(clientsOptions.BaseUrl);
        client.Timeout = TimeSpan.FromSeconds(clientsOptions.Timeout);
    }
}