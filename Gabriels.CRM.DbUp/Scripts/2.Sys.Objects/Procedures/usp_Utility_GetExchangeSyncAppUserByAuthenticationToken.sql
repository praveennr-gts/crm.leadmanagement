SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetExchangeSyncAppUserByAuthenticationToken') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetExchangeSyncAppUserByAuthenticationToken
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetExchangeSyncAppUserByAuthenticationToken] @AuthenticationToken VARCHAR(500)
	,@SyncType INT
	,@SyncProviderType INT = 1
AS
BEGIN
	SELECT k.IdAppUser
		,dbo.udf_CRM_GetPrimaryAccount(k.IdAccountGroup, k.IdAccount) AS IdAccount
		,k.IdAccountGroup
		,k.IdRecord AS IdAgent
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
					INNER JOIN dbo.AppUser au WITH (NOLOCK) ON a.IdAppUser = au.IdAppUser
					LEFT JOIN dbo.Lead b WITH (NOLOCK) ON a.IdLead = b.IdLead
					LEFT JOIN dbo.Contact c WITH (NOLOCK) ON b.IdContact = c.IdContact
					WHERE au.IdAccountGroup = k.IdAccountGroup
						AND au.IdAccount = k.IdAccount
						AND (
							a.IdAppUser = k.IdAppUser
							OR (
								dbo.udf_IsUserAuthorized(au.IdAppUser, 'exchange-sync') = 1
								AND c.IdAgent = k.IdRecord
								) -- Admin created lead event
							OR (
								dbo.udf_IsUserAuthorized(au.IdAppUser, 'exchange-sync') = 1
								AND a.IsPrivate = 'N'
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
				AND EXISTS (
					SELECT a.IdContact
					FROM dbo.Contact a WITH (NOLOCK)
					WHERE a.IdAccountGroup = k.IdAccountGroup
						AND a.IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](k.IdAccountGroup, k.IdAccount)
						AND a.IdAgent = k.IdRecord
						AND (
							(
								a.DateModified >= ISNULL(ae.ExchangeSyncContactFolderLastSyncTimeStamp, 0)
								AND @SyncProviderType = 1
								)
							OR (
								a.DateModified >= ISNULL(ae.ExchangeServerSyncContactFolderLastSyncTimeStamp, 0)
								AND @SyncProviderType = 3
								)
							)
					)
				THEN 'Y'
			ELSE 'N'
			END AS ShouldSyncXcelerateToExchange
		,CASE 
		    WHEN @SyncProviderType = 1
				THEN
					CASE 
						WHEN @SyncType = 10
							THEN ae.ExchangeSyncCalendarLastModifiedToken
						WHEN @SyncType = 20
							THEN ae.ExchangeSyncContactFolderLastModifiedToken
						ELSE ExchangeSyncSentMailFolderLastModifiedToken
					END 
				ELSE
					CASE 
						WHEN @SyncType = 10
							THEN ae.ExchangeServerSyncCalendarLastModifiedToken
						WHEN @SyncType = 20
							THEN ae.ExchangeServerSyncContactFolderLastModifiedToken
						ELSE ExchangeServerSyncSentMailFolderLastModifiedToken
						END 
		END AS 'ExchangeSyncLastModifiedToken'
		,CASE 
		    WHEN @SyncProviderType = 1
				THEN
					CASE 
						WHEN @SyncType = 10
							THEN ISNULL(ae.ExchangeSyncCalendarLastSyncTimeStamp, '1970/1/1')
						WHEN @SyncType = 20
							THEN ISNULL(ae.ExchangeSyncContactFolderLastSyncTimeStamp, '1970/1/1')
						ELSE ISNULL(ae.ExchangeSyncSentMailFolderLastSyncTimeStamp, '1970/1/1')
					END 
				ELSE
					CASE 
						WHEN @SyncType = 10
							THEN ISNULL(ae.ExchangeServerSyncCalendarLastSyncTimeStamp, '1970/1/1')
						WHEN @SyncType = 20
							THEN ISNULL(ae.ExchangeServerSyncContactFolderLastSyncTimeStamp, '1970/1/1')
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
	FROM dbo.AppUser k WITH (NOLOCK)
	INNER JOIN AppUser_ExchangeSync ae WITH (NOLOCK) ON ae.IdAppUser = k.IdAppUser
	WHERE k.AuthenticationToken = @AuthenticationToken
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetExchangeSyncAppUserByAuthenticationToken
	TO [crm]