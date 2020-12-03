SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_GetExchangeSyncAppUserByAuthenticationToken] @AuthenticationToken VARCHAR(500)
	,@SyncType INT
	,@SyncProviderType INT = 1
AS
BEGIN
	SELECT k.IdAppUser
		,dbo.udf_CRM_GetPrimaryAccount(k.IdAccountGroup, k.IdAccount) AS IdAccount
		,k.IdAccountGroup
		,k.IdAgent AS IdAgent
		,k.AuthenticationToken
		,CASE 
			WHEN @SyncProviderType = 1
				THEN ae.ExchangeSyncIdCalendar
			ELSE ae.ExchangeServerSyncIdCalendar
			END AS 'ExchangeSyncIdCalendar'
		,CASE 
			WHEN @SyncProviderType = 1
				THEN ae.ExchangeSyncIdContactFolder
			ELSE ae.ExchangeServerSyncIdContactFolder
			END AS 'ExchangeSyncIdContactFolder'
		,CASE 
			WHEN @SyncProviderType = 1
				THEN ''
			ELSE ''
			END AS 'ExchangeSyncSentEmail'
		,CASE 
			WHEN @SyncType = 10
				AND EXISTS (
					SELECT a.IdCalendarEvent
					FROM dbo.CalendarEvent a WITH (NOLOCK)
					INNER JOIN dbo.vw_AppUser_AppUserContexts au WITH (NOLOCK) ON a.IdAppUser = au.IdAppUser
						AND DefaultContext = 1
					LEFT JOIN dbo.Contact c WITH (NOLOCK) ON a.IdContact = c.IdContact
						WHERE au.IdAccountGroup = k.IdAccountGroup
						AND au.IdAccount = k.IdAccount
						AND dbo.udf_IsUserAuthorized(au.IdAppUser, 'exchange-sync') = 1
						AND a.IdAppUser = k.IdAppUser
						AND (
								c.IdAgent = k.Idagent -- Admin created lead event
								OR (
										a.IsPrivate = 'N'
										AND ISNULL(a.IdLead, 0) = 0
									) -- Admin created public event without lead

							)
						AND (
							(
								a.DateModified >= ISNULL(ae.ExchangeSyncCalendarLastSyncTimeStamp, 0)
								AND @SyncProviderType = 1
								)
							OR (
								a.DateModified >= ISNULL(ae.ExchangeServerSyncCalendarLastSyncTimeStamp, 0)
								AND @SyncProviderType = 3
								)
							)
					)
				THEN 'Y'
			WHEN @SyncType = 20
				THEN 'N'
			ELSE 'N' 
			END AS ShouldSyncXcelerateToExchange
		,CASE 
			WHEN @SyncProviderType = 1
				THEN CASE 
						WHEN @SyncType = 10
							THEN ae.ExchangeSyncCalendarLastModifiedToken
						WHEN @SyncType = 20
							THEN ae.ExchangeSyncContactFolderLastModifiedToken
						WHEN @SyncType = 40
							THEN ae.ExchangeSyncInboxLastModifiedToken 
						ELSE ExchangeSyncSentMailFolderLastModifiedToken
						END
			ELSE CASE 
					WHEN @SyncType = 10
						THEN ae.ExchangeServerSyncCalendarLastModifiedToken
					WHEN @SyncType = 20
						THEN ae.ExchangeServerSyncContactFolderLastModifiedToken
					WHEN @SyncType = 40
							THEN ae.ExchangeServerSyncInboxLastModifiedToken  
					ELSE ExchangeServerSyncSentMailFolderLastModifiedToken
					END
			END AS 'ExchangeSyncLastModifiedToken'
		,CASE 
			WHEN @SyncProviderType = 1
				THEN CASE 
						WHEN @SyncType = 10
							THEN ISNULL(ae.ExchangeSyncCalendarLastSyncTimeStamp, '1970/1/1')
						WHEN @SyncType = 20
							THEN ISNULL(ae.ExchangeSyncContactFolderLastSyncTimeStamp, '1970/1/1')
						WHEN @SyncType = 40
							THEN ISNULL(ae.ExchangeSyncInboxLastSyncTimeStamp , '1970/1/1')
						ELSE ISNULL(ae.ExchangeSyncSentMailFolderLastSyncTimeStamp, '1970/1/1')
						END
			ELSE CASE 
					WHEN @SyncType = 10
						THEN ISNULL(ae.ExchangeServerSyncCalendarLastSyncTimeStamp, '1970/1/1')
					WHEN @SyncType = 20
						THEN ISNULL(ae.ExchangeServerSyncContactFolderLastSyncTimeStamp, '1970/1/1')
					WHEN @SyncType = 40
							THEN ISNULL(ae.ExchangeServerSyncInboxLastSyncTimeStamp  , '1970/1/1')
					ELSE ISNULL(ae.ExchangeServerSyncSentMailFolderLastSyncTimeStamp, '1970/1/1')
					END
			END AS 'ExchangeSyncLastSyncTimeStamp'
		,k.Email
		,ISNULL(ae.ExchangeSyncEnabled, 0) AS ExchangeSyncEnabled
		,ae.ExchangeSyncRefreshToken
		,ae.ExchangeSyncAccessToken
		,ae.ExchangeSyncExpirationDate
		,ISNULL(ae.ExchangeServerSyncEnabled, 0) AS ExchangeServerSyncEnabled
		,ae.ExchangeServerEmail
		,ae.ExchangeServerLogin
		,ae.ExchangeServer
		,ae.ExchangeServerPassword
		,ae.ExchangeAutoSyncEnabled
		,k.AccountHierarchy
		,CP.IdWebsite
		,k.IdAppUserContext
	FROM dbo.vw_AppUser_AppUserContexts k WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts CP ON k.IdAccountGroup = CP.IdAccountGroup AND k.IdAccount = CP.IdAccount
	INNER JOIN AppUser_ExchangeSync ae WITH (NOLOCK) ON ae.IdAppUser = k.IdAppUser
	WHERE k.AuthenticationToken = @AuthenticationToken
		AND k.DefaultContext = 1
END
GO

GRANT EXEC ON [usp_Utility_GetExchangeSyncAppUserByAuthenticationToken]
TO CRM
GO