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

using ratel_backend_creatures_e2e.Auxilliary;
using ratel_shared_auxiliary.Services.Abstract;
using Shouldly;

namespace ratel_backend_creatures_e2e.Tests;

/// <summary>
/// Tests, related to sessions
/// </summary>
public class SessionsTests
(
    ApiFixture fixture
) : IClassFixture<ApiFixture>
{
    /// <summary>
    /// We must be able to create session for just registered creature
    /// </summary>
    [Fact]
    public async Task SessionCreationMustBeSuccessful()
    {
        #region Arrange
        
            var login = LoginsHelper.GenerateLogin();
            var password = PasswordsHelper.GeneratePassword();
            
            var registrationErrors = await fixture.RegistrationClient.RegisterAsync
            (
                login, password
            );
            
            registrationErrors.ShouldBeEmpty();
        
        #endregion
        
        #region Act

            var session = await fixture.SessionsClient.CreateSessionAsync(login, password);

        #endregion

        #region Assert

            session.errors.ShouldBeEmpty();
            session.refreshToken.ShouldNotBeNullOrWhiteSpace();
            session.accessToken.ShouldNotBeNullOrWhiteSpace();
            session.accessTokenExpiration.ShouldNotBeNull();
            session.accessTokenExpiration.Value.ShouldBeGreaterThan(fixture.TimeProvider.GetNow());

        #endregion
    }
}