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

using ratel_backend_creatures_dtos.Constants;
using ratel_shared_e2e.Fixtures;
using ratel_shared_e2e.Helpers;
using Shouldly;

namespace ratel_backend_creatures_e2e.Tests;

/// <summary>
/// Tests, related to creatures
/// </summary>
public class CreaturesTests
(
    ApiFixture fixture
) : IClassFixture<ApiFixture>
{
    /// <summary>
    /// Creature ID is available after registration
    /// </summary>
    [Fact]
    public async Task CreatureIdMustBeAvailableAfterRegistration()
    {
        #region Arrange

            var creatureLogin = LoginsHelper.GenerateLogin();
        
        #endregion
        
        #region Act
        
            await fixture.UnauthenticatedSession.RegistrationClient.RegisterAsync
            (
                creatureLogin, PasswordsHelper.GeneratePassword()
            );

            var loginsToIds = await fixture
                .UnauthenticatedSession.
                CreaturesClient
                .GetIdsByLoginsAsync
                (
                    [
                        creatureLogin
                    ]
                );

        #endregion

        #region Assert
        
            loginsToIds.ShouldNotBeEmpty();
            loginsToIds.Count.ShouldBe(1);
            loginsToIds.ShouldContainKey(creatureLogin);
            loginsToIds[creatureLogin].ShouldNotBeNull();

        #endregion
    }
    
    /// <summary>
    /// Unknown creatures have null ID
    /// </summary>
    [Fact]
    public async Task UnknownCreaturesMustHaveNullId()
    {
        #region Arrange

            var knownCreatureLogin = LoginsHelper.GenerateLogin();
            var unknownCreatureLogin = "UnknownYiffer";
        
        #endregion
        
        #region Act
        
            await fixture
                .UnauthenticatedSession
                .RegistrationClient
                .RegisterAsync
                (
                    knownCreatureLogin, PasswordsHelper.GeneratePassword()
                );

            var loginsToIds = await fixture
                .UnauthenticatedSession
                .CreaturesClient
                .GetIdsByLoginsAsync
                (
                    [
                        knownCreatureLogin, unknownCreatureLogin
                    ]
                );

        #endregion

        #region Assert
        
            loginsToIds.ShouldNotBeEmpty();
            loginsToIds.Count.ShouldBe(2);
            
            loginsToIds.ShouldContainKey(knownCreatureLogin);
            loginsToIds[knownCreatureLogin].ShouldNotBeNull();
            
            loginsToIds.ShouldContainKey(unknownCreatureLogin);
            loginsToIds[unknownCreatureLogin].ShouldBeNull();

        #endregion
    }
    
    /// <summary>
    /// Administrative account must exist and have required roles
    /// </summary>
    [Fact]
    public async Task AdministrativeAccountMustExistAndHaveRequiredRoles()
    {
        
        #region Act - Get accounts

            var administrativeAccountsIds = await fixture
                .UnauthenticatedSession
                .CreaturesClient
                .GetIdsByLoginsAsync
                (
                    [
                        fixture.AdministratorAccountSettings.Login
                    ]
                );

        #endregion

        #region Assert

        administrativeAccountsIds.ShouldNotBeNull();
        administrativeAccountsIds.ShouldNotBeEmpty();
        administrativeAccountsIds.Count.ShouldBe(1);
        administrativeAccountsIds.ShouldContainKey(fixture.AdministratorAccountSettings.Login);
        administrativeAccountsIds[fixture.AdministratorAccountSettings.Login].ShouldNotBeNull();

        #endregion
        
        #region Arrange - Administrative account ID

            var administrativeAccountId = administrativeAccountsIds[fixture.AdministratorAccountSettings.Login]!.Value;
        
        #endregion
        
        #region Act - Get roles
        
            var assignedRoles = await fixture
                .UnauthenticatedSession
                .RolesClient
                .GetRolesByCreaturesIdsAsync
                (
                    [
                        administrativeAccountId
                    ]
                );
        
        #endregion
        
        #region Assert - Roles

            assignedRoles.ShouldNotBeNull();
            assignedRoles.ShouldNotBeEmpty();
            assignedRoles.Count.ShouldBe(1);
            assignedRoles[administrativeAccountId].ShouldNotBeNull();
            assignedRoles[administrativeAccountId].ShouldNotBeEmpty();
            assignedRoles[administrativeAccountId].ShouldContain(ServerRole.User);
            assignedRoles[administrativeAccountId].ShouldContain(ServerRole.Administrator);
        
        #endregion
    }
}