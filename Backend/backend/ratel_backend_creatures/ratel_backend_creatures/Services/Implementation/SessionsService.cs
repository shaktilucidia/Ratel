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

using System.Data;
using System.Net;
using Microsoft.AspNetCore.Identity;
using ratel_backend_creatures_dtos.Sessions.Enums;
using ratel_backend_creatures.DAO.Models.Creatures;
using ratel_backend_creatures.DAO.Models.Sessions;
using ratel_backend_creatures.DAO.Services.Abstract;
using ratel_backend_creatures.Enums.Sessions;
using ratel_backend_creatures.Helpers.Sessions;
using ratel_backend_creatures.Services.Abstract;
using ratel_shared_auxiliary.Extensions;
using ratel_shared_auxiliary.Helpers;
using ratel_shared_auxiliary.Services.Abstract;
using ratel_shared_auxiliary.UoW.Abstract;
using ratel_shared_auxiliary.Validators;

namespace ratel_backend_creatures.Services.Implementation;

public class SessionsService
(
    UserManager<CreatureDbo> userManager,
    SignInManager<CreatureDbo> signInManager,
    IUnitOfWork unitOfWork,
    ITimeProvider timeProvider,
    ISessionsDao sessionsDao,
    IAccessTokensService accessTokensService,
    ILogger<SessionsService> logger
) : ISessionsService
{
    public async Task
    <
        (
            IReadOnlySet<SessionCreationError> errors,
            string? refreshToken,
            string? accessToken,
            DateTime? accessTokenExpiration
        )
    > CreateAsync
    (
        string login,
        string password,
        IPAddress source,
        string deviceInfo,
        CancellationToken cancellationToken
    )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(deviceInfo);
        
        var errors = new HashSet<SessionCreationError>();
        
        if (string.IsNullOrWhiteSpace(login))
        {
            errors.AddUnique(SessionCreationError.LoginEmpty);
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            errors.AddUnique(SessionCreationError.PasswordEmpty);
        }
        
        if (errors.Count is not 0)
        {
            return
            (
                errors,
                null,
                null,
                null
            );
        }
        
        var creature = await userManager.FindByNameAsync(login);

        if (creature is null)
        {
            return
            (
                new HashSet<SessionCreationError>()
                {
                    SessionCreationError.CreatureNotFound
                },
                null,
                null,
                null
            );
        }
        
        if (await userManager.GetTwoFactorEnabledAsync(creature))
        {
            throw new NotImplementedException("2FA is not implemented yet");
        }

        var result = await signInManager.CheckPasswordSignInAsync
        (
            creature,
            password,
            lockoutOnFailure: false
        );

        if (!result.Succeeded)
        {
            return
            (
                new HashSet<SessionCreationError>()
                {
                    SessionCreationError.WrongPassword
                },
                null,
                null,
                null
            );
        }
        
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);
        
        #region Creating session

            var now = timeProvider.GetNow();
            var sessionId = SecureGuidGenerator.Generate();
            var refreshToken = SessionsRefreshTokensHelper.Create();
            
            var session = new CreatureSessionDbo()
            {
                Id = sessionId,
                CreatureId = creature.Id,
                Name = SecureStringsGenerator.Generate(Constants.Sessions.SessionDefaultNameLength),
                
                RefreshTokens = new List<SessionRefreshTokenDbo>()
                {
                    new SessionRefreshTokenDbo()
                    {
                        Id = SecureGuidGenerator.Generate(),
                        SessionId = sessionId,
                        Hash = SessionsRefreshTokensHelper.Hash(refreshToken),
                        CreatedAt = now,
                        UsedAt = null
                    }
                },
                
                Events = new List<SessionEventDbo>()
                {
                    new SessionEventDbo()
                    {
                        Id = SecureGuidGenerator.Generate(),
                        SessionId = sessionId,
                        OccurredAt = now,
                        Type = SessionEventType.Created,
                        Source = source,
                        DeviceInfo = deviceInfo
                    }
                }
            };

            await sessionsDao.CreateSessionAsync(session, cancellationToken);
        
            await transaction.CommitAsync(cancellationToken);
            
        #endregion

        var accessToken = accessTokensService.Issue
        (
            creature.Id,
            sessionId,
            Constants.Sessions.AccessTokenIssuer,
            ratel_shared_auxiliary.Constants.Sessions.AccessTokenAudience
        );

        return
        (
            new HashSet<SessionCreationError>(),
            refreshToken,
            accessToken.Value,
            accessToken.ExpiresAt
        );
    }

    public Task
    <
        (
            bool isRevoked,
            DateTime lastActivityTime
        )?
    > GetSessionInfoAsync(Guid creatureId, Guid sessionId, CancellationToken cancellationToken)
    {
        GuidsValidator.MustBeNonEmpty(creatureId);
        GuidsValidator.MustBeNonEmpty(sessionId);
        
        return sessionsDao.GetSessionInfoAsync(creatureId, sessionId, cancellationToken);
    }

    public async Task<IReadOnlyCollection
    <
        (
            Guid id,
            string name,
            bool isExpired,
            bool isRevoked,
            DateTime lastActivityTime,
            IPAddress lastActivitySource,
            string lastActivityDeviceInfo
        )
    >> ListSessionsForCreatureAsync
    (
        Guid creatureId,
        bool isListExpired,
        bool isListRevoked,
        CancellationToken cancellationToken
    )
    {
        var now = timeProvider.GetNow();
        
        return (await sessionsDao
            .ListSessionsForCreatureAsync(creatureId, isListExpired, isListRevoked, cancellationToken))
            .Select
            (
                s
                =>
                {
                    var lastEvent = s.Events.MaxBy(e => e.OccurredAt)!; 
                    
                    return (
                        s.Id,
                        s.Name,
                        SessionsHelper.IsSessionExpired(now, lastEvent.OccurredAt),
                        s.Events.Any(e => e.Type == SessionEventType.Revoked),
                        lastEvent.OccurredAt,
                        lastEvent.Source,
                        lastEvent.DeviceInfo
                    );
                }
            )
            .ToList();
    }

    public async Task
    <
        (
            IReadOnlySet<RefreshAccessTokenError> errors,
            string? refreshToken,
            string? accessToken,
            DateTime? accessTokenExpiration
        )
    > RefreshTokensAsync
    (
        Guid sessionId,
        string refreshToken,
        IPAddress source,
        string deviceInfo,
        CancellationToken cancellationToken
    )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(deviceInfo);
        
        var errors = new HashSet<RefreshAccessTokenError>();
        
        if (sessionId == Guid.Empty)
        {
            errors.AddUnique(RefreshAccessTokenError.SessionIdIsEmpty);
        }

        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            errors.AddUnique(RefreshAccessTokenError.TokenIsEmpty);
        }
        
        if (errors.Count is not 0)
        {
            return
            (
                errors,
                null,
                null,
                null
            );
        }

        var refreshTokenHash = SessionsRefreshTokensHelper.Hash(refreshToken);

        var creatureId = await sessionsDao.GetCreatureIdBySessionAndRefreshTokenAsync
        (
            sessionId,
            refreshTokenHash,
            cancellationToken
        );

        if (!creatureId.HasValue)
        {
            logger.LogWarning
            (
                """
                Attempt to refresh token for session with ID = {SessionId} and refresh token {RefreshToken},
                but no creature found for this pair
                """,
                sessionId,
                refreshToken
            );
            
            return
            (
                new HashSet<RefreshAccessTokenError>()
                {
                    RefreshAccessTokenError.UnableToRefresh
                },
                null,
                null,
                null
            );
        }

        // TODO: Lock tables here

        var sessionInfo = await sessionsDao
            .GetSessionInfoAsync
            (
                creatureId.Value,
                sessionId,
                cancellationToken
            );

        if (!sessionInfo.HasValue)
        {
            throw new InvalidOperationException
            (
                $"""
                Can't find a session for Creature ID = { creatureId.Value } and session ID = { sessionId },
                while we found it before. Did session just got deleted at all?
                """
                );
        }

        if (sessionInfo.Value.isRevoked)
        {
            logger.LogWarning
            (
                """
                Attempt to refresh access token for session with ID = {SessionId} and refresh token {RefreshToken},
                creature ID = {CreatureId}, but session is revoked!
                """,
                sessionId,
                refreshToken,
                creatureId.Value
            );
            
            return
            (
                new HashSet<RefreshAccessTokenError>()
                {
                    RefreshAccessTokenError.UnableToRefresh
                },
                null,
                null,
                null
            );
        }
        
        var now = timeProvider.GetNow();
        var sessionExpirationTime = SessionsHelper.CalculateSessionExpirationTime(sessionInfo.Value.lastActivityTime);

        if (SessionsHelper.IsSessionExpired(now, sessionExpirationTime))
        {
            logger.LogWarning
            (
                """
                Attempt to refresh access token for session with ID = {SessionId} and refresh token {RefreshToken},
                creature ID = {CreatureId}, but session expired at {ExpirationTime}!
                """,
                sessionId,
                refreshToken,
                creatureId.Value,
                sessionExpirationTime
            );
            
            return
            (
                new HashSet<RefreshAccessTokenError>()
                {
                    RefreshAccessTokenError.UnableToRefresh
                },
                null,
                null,
                null
            );
        }
        
        #region Regenerating tokens

        var newRefreshToken = SessionsRefreshTokensHelper.Create();
        
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken, IsolationLevel.Serializable);
        
            await sessionsDao.MarkRefreshTokenAsUsedAsync(sessionId, refreshTokenHash, cancellationToken);
            
            await sessionsDao.AddEventToSessionAsync
            (
                sessionId,
                new SessionEventDbo()
                {
                    Id = SecureGuidGenerator.Generate(),
                    SessionId = sessionId,
                    OccurredAt = now,
                    Type = SessionEventType.Updated,
                    Source = source,
                    DeviceInfo = deviceInfo
                },
                cancellationToken
            );

            await sessionsDao.AddRefreshTokenToSessionAsync
            (
                sessionId,
                new SessionRefreshTokenDbo()
                {
                    Id = SecureGuidGenerator.Generate(),
                    SessionId = sessionId,
                    Hash = SessionsRefreshTokensHelper.Hash(newRefreshToken),
                    CreatedAt = now,
                    UsedAt = null
                },
                cancellationToken
            );
            
        await transaction.CommitAsync(cancellationToken);
        
        var accessToken = accessTokensService.Issue
        (
            creatureId.Value,
            sessionId,
            Constants.Sessions.AccessTokenIssuer,
            ratel_shared_auxiliary.Constants.Sessions.AccessTokenAudience
        );
        
        #endregion
        
        return
        (
            new HashSet<RefreshAccessTokenError>(),
            newRefreshToken,
            accessToken.Value,
            accessToken.ExpiresAt
        );
    }

    public async Task<IReadOnlySet<SessionsTerminationError>> TerminateSessionsAsync
    (
        Guid creatureId,
        Guid currentSessionId,
        SessionsTerminationMode mode,
        IReadOnlySet<Guid>? sessionsIds,
        IPAddress source,
        string deviceInfo,
        CancellationToken cancellationToken
    )
    {
        GuidsValidator.MustBeNonEmpty(creatureId);
        GuidsValidator.MustBeNonEmpty(currentSessionId);
        ArgumentException.ThrowIfNullOrWhiteSpace(deviceInfo);

        if (sessionsIds != null && mode != SessionsTerminationMode.List)
        {
            throw new ArgumentException("Sessions IDs must be null for all modes, except List!", nameof(sessionsIds));
        }

        if (mode == SessionsTerminationMode.List)
        {
            if (sessionsIds == null)
            {
                throw new ArgumentException("Sessions IDs must be provided in List mode!", nameof(sessionsIds));
            }
            
            if (sessionsIds.Count is 0)
            {
                return new HashSet<SessionsTerminationError>() { SessionsTerminationError.SessionsIdsListIsEmpty };
            }

            if (sessionsIds.Any(sid => sid == Guid.Empty))
            {
                return new HashSet<SessionsTerminationError>() { SessionsTerminationError.EmptySessionId };
            }
        }

        #region Determining what to terminate
        
            HashSet<Guid> sessionsToTerminate = mode switch
            {
                SessionsTerminationMode.Current => [currentSessionId],
                
                SessionsTerminationMode.List => (HashSet<Guid>)sessionsIds!,
                
                SessionsTerminationMode.All => (HashSet<Guid>)await sessionsDao
                                                .GetAllOpenSessionsIdsForCreatureAsync(creatureId, cancellationToken),
                
                SessionsTerminationMode.AllExceptCurrent => (await sessionsDao
                                                                .GetAllOpenSessionsIdsForCreatureAsync(creatureId, cancellationToken))
                                                                .Except([currentSessionId])
                                                                .ToHashSet(),
                
                _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unknown sessions termination mode!")
            };
            
        #endregion

        #region Are those are our creature sessions?

        if (mode == SessionsTerminationMode.Current || mode == SessionsTerminationMode.List)
        {
            if (!await sessionsDao.AreSessionsOpenAndBelongsToCreatureAsync
                (
                    creatureId,
                    sessionsToTerminate,
                    cancellationToken
                )
            )
            {
                return new HashSet<SessionsTerminationError>() { SessionsTerminationError.InvalidSessionId };
            }
        }

        #endregion
        
        #region Terminating

            var now = timeProvider.GetNow();

            var eventsToInsert = sessionsToTerminate
                .Select
                (
                    id
                    =>
                    new SessionEventDbo()
                    {
                        Id = SecureGuidGenerator.Generate(),
                        SessionId = id,
                        OccurredAt = now,
                        Type = SessionEventType.Revoked,
                        Source = source,
                        DeviceInfo = deviceInfo
                    }
                )
                .ToHashSet();
        
            await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);

            await sessionsDao.MassAddSessionsEventsAsync(eventsToInsert, cancellationToken);
            
            await transaction.CommitAsync(cancellationToken);
        
        #endregion
        
        return new HashSet<SessionsTerminationError>();
    }
}