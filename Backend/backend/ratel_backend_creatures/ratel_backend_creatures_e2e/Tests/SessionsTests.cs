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
using ratel_backend_creatures_dtos.Sessions.Enums;
using ratel_shared_auxiliary.Validators;
using ratel_shared_e2e.Auxiliary;
using ratel_shared_e2e.Fixtures;
using ratel_shared_e2e.Helpers;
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
    /// Empty login must produce validation error
    /// </summary>
    [Fact]
    public async Task EmptyLoginMustProduceValidationError()
    {
        #region Act

            var session = await fixture
                .UnauthenticatedSession
                .SessionsClient
                .CreateSessionAsync(string.Empty, PasswordsHelper.GenerateCorrectPassword());

        #endregion
        
        #region Assert

            session.errors.ShouldContain(SessionCreationError.LoginEmpty);
            session.refreshToken.ShouldBeNull();
            session.accessToken.ShouldBeNull();
            session.accessTokenExpiration.ShouldBeNull();

        #endregion
    }
    
    /// <summary>
    /// Empty password must produce validation error
    /// </summary>
    [Fact]
    public async Task EmptyPasswordMustProduceValidationError()
    {
        #region Act

        var session = await fixture
            .UnauthenticatedSession
            .SessionsClient
            .CreateSessionAsync(LoginsHelper.GenerateLogin(), string.Empty);

        #endregion
        
        #region Assert

            session.errors.ShouldContain(SessionCreationError.PasswordEmpty);
            session.refreshToken.ShouldBeNull();
            session.accessToken.ShouldBeNull();
            session.accessTokenExpiration.ShouldBeNull();

        #endregion
    }
    
    /// <summary>
    /// Wrong login must produce "creature not found" error
    /// </summary>
    [Fact]
    public async Task WrongLoginMustProduceCreatureNotFoundError()
    {
        #region Arrange

            var creature = await fixture.RegisterCreature();
        
        #endregion
        
        #region Act

        var session = await fixture
            .UnauthenticatedSession
            .SessionsClient
            .CreateSessionAsync(LoginsHelper.GenerateLogin(), creature.password);

        #endregion
        
        #region Assert

            session.errors.ShouldContain(SessionCreationError.CreatureNotFound);
            session.refreshToken.ShouldBeNull();
            session.accessToken.ShouldBeNull();
            session.accessTokenExpiration.ShouldBeNull();

        #endregion
    }
    
    /// <summary>
    /// Wrong password must produce "wrong password" error
    /// </summary>
    [Fact]
    public async Task WrongPasswordMustProduceWrongPasswordError()
    {
        #region Arrange

            var creature = await fixture.RegisterCreature();
        
        #endregion
        
        #region Act

            var session = await fixture
                .UnauthenticatedSession
                .SessionsClient
                .CreateSessionAsync(creature.login, PasswordsHelper.GenerateCorrectPassword());

        #endregion
        
        #region Assert

            session.errors.ShouldContain(SessionCreationError.WrongPassword);
            session.refreshToken.ShouldBeNull();
            session.accessToken.ShouldBeNull();
            session.accessTokenExpiration.ShouldBeNull();

        #endregion
    }
    
    /// <summary>
    /// We must be able to create session for just registered creature
    /// </summary>
    [Fact]
    public async Task SessionCreationMustBeSuccessful()
    {
        #region Arrange

            var creature = await fixture.RegisterCreature();
        
        #endregion
        
        #region Act

            var session = await fixture
                .UnauthenticatedSession
                .SessionsClient
                .CreateSessionAsync(creature.login, creature.password);

        #endregion

        #region Assert

            session.errors.ShouldBeEmpty();
            session.refreshToken.ShouldNotBeNullOrWhiteSpace();
            session.accessToken.ShouldNotBeNullOrWhiteSpace();
            session.accessTokenExpiration.ShouldNotBeNull();
            session.accessTokenExpiration.Value.ShouldBeGreaterThan(fixture.TimeProvider.GetNow());

        #endregion
    }

    /// <summary>
    /// Get session info must produce exception if not authenticated
    /// </summary>
    [Fact]
    public async Task GetSessionInfoMustProduceExceptionIfNotAuthenticated()
    {
        #region Arrange

            var creature = await fixture.RegisterCreature();
                
            await fixture
                .UnauthenticatedSession
                .SessionsClient
                .CreateSessionAsync(creature.login, creature.password);
        
        #endregion
        
        #region Act

            var act = fixture
                .UnauthenticatedSession
                .SessionsClient
                .GetCurrentSessionInfoAsync();

        #endregion
        
        #region Assert
        
            var exception = await act.ShouldThrowAsync<HttpRequestException>();
            
            exception.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        
        #endregion
    }
    
    /// <summary>
    /// Get session info must produce correct answer if authenticated
    /// </summary>
    [Fact]
    public async Task GetSessionInfoMustBeSuccessfulIfAuthenticated()
    {
        #region Arrange

            var creature = await fixture.RegisterCreature();
            
            var sessionInfo = await fixture
                .UnauthenticatedSession
                .SessionsClient
                .CreateSessionAsync(creature.login, creature.password);
            
            var session = fixture.UseSession(sessionInfo.accessToken!);
        
        #endregion
        
        #region Act

            var info = await session
                .SessionsClient
                .GetCurrentSessionInfoAsync();

        #endregion
        
        #region Assert

            var now = fixture.TimeProvider.GetNow();
        
            GuidsValidator.MustBeNonEmpty(info.creatureId);
            GuidsValidator.MustBeNonEmpty(info.sessionId);
            info.sessionValidTill.ShouldBeGreaterThan(now);
            info.accessTokenValidTill.ShouldBeGreaterThan(now);

        #endregion
    }
    
    /// <summary>
    /// Get sessions list must produce exception if not authenticated
    /// </summary>
    [Fact]
    public async Task GetSessionsListMustProduceExceptionIfNotAuthenticated()
    {
        #region Arrange

            var creature = await fixture.RegisterCreature();
                
            await fixture
                .UnauthenticatedSession
                .SessionsClient
                .CreateSessionAsync(creature.login, creature.password);
        
        #endregion
        
        #region Act

            var task = fixture
                .UnauthenticatedSession
                .SessionsClient
                .ListCreatureSessionsAsync();

        #endregion
        
        #region Assert

            await task.RunAndExpectHttpError(HttpStatusCode.Unauthorized);

        #endregion
    }
    
    /// <summary>
    /// Get sessions list must produce correct result if authenticated
    /// </summary>
    [Fact]
    public async Task GetSessionsListMustBeSuccessfulIfAuthenticated()
    {
        #region Arrange

            var creature = await fixture.RegisterCreature();

            var accessTokens = new Dictionary<string, string>();

            const int sessionsCount = 10;
            
            var sessionCreatedAfter = fixture.TimeProvider.GetNow();
            
            for (var sn = 0; sn < sessionsCount; sn++)
            {
                accessTokens.TryAdd
                (
                    $"session { sn }",
                    (
                        await fixture
                            .UnauthenticatedSession
                            .SessionsClient
                            .CreateSessionAsync(creature.login, creature.password)
                    )
                    .accessToken!
                );    
            }
            
        #endregion
        
        #region Act

            var list = await fixture
                .UseSession(accessTokens.First().Value)
                .SessionsClient
                .ListCreatureSessionsAsync();

        #endregion
        
        #region Assert

            var now = fixture.TimeProvider.GetNow();
        
            list.ShouldNotBeEmpty();
            list.Count.ShouldBe(sessionsCount);

            foreach (var s in list)
            {
                s.id.ShouldNotBe(Guid.Empty);
                s.isExpired.ShouldBe(false);
                s.isRevoked.ShouldBe(false);
                s.lastActivityTime.ShouldBeGreaterThanOrEqualTo(sessionCreatedAfter);
                s.lastActivityTime.ShouldBeLessThanOrEqualTo(now);
                s.lastActivityDeviceInfo.ShouldNotBeEmpty();
            }

        #endregion
    }
}