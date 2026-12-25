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
using ratel_backend_creatures_client.Services.Abstract;
using ratel_shared_e2e.Sessions.Abstract;

namespace ratel_shared_e2e.Auxiliary;

/// <summary>
/// Container with creature's session
/// </summary>
public class CreatureSession(ServiceProvider provider) : ICreatureSession, IAsyncDisposable
{
    #region Clients

        public IRegistrationClient RegistrationClient => provider.GetRequiredService<IRegistrationClient>();
        public ICreaturesClient CreaturesClient => provider.GetRequiredService<ICreaturesClient>();
        public IRolesClient RolesClient => provider.GetRequiredService<IRolesClient>();
        public ISessionsClient SessionsClient => provider.GetRequiredService<ISessionsClient>();

    #endregion
    
    public async ValueTask DisposeAsync()
    {
        await DisposeAsyncCore().ConfigureAwait(false);
        GC.SuppressFinalize(this);
    }

    protected virtual async ValueTask DisposeAsyncCore()
    {
        await provider.DisposeAsync().ConfigureAwait(false);
    }
}