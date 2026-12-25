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

using ratel_shared_e2e.Fixtures;
using ratel_shared_e2e.Helpers;
using Shouldly;

namespace ratel_shared_e2e.Auxiliary;

/// <summary>
/// Helper to work with creatures
/// </summary>
public static class CreaturesHelper
{
    /// <summary>
    /// Create creature
    /// </summary>
    /// <param name="fixture">Api fixture</param>
    /// <returns>Tuple with login and password</returns>
    public static async Task
    <
        (
            string login,
            string password
        )
    > RegisterCreature(this ApiFixture fixture)
    {
        var login = LoginsHelper.GenerateLogin();
        var password = PasswordsHelper.GeneratePassword();

        await using var emptySession = fixture.UseSession();
        
        (await emptySession.RegistrationClient.RegisterAsync
        (
            login, password
        )).ShouldBeEmpty();
        
        return (login, password);
    }
}