SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetExchangeSyncAppUserByAuthenticationToken') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetExchangeSyncAppUserByAuthenticationToken
GO

CREATE PROCEDURE usp_Utility_GetExchangeSyncAppUserByAuthenticationToken @AuthenticationToken VARCHAR(500)
	,@SyncType INT
AS
BEGIN
	SELECT k.IdAppUser
		,dbo.udf_CRM_GetPrimaryAccount(k.IdAccountGroup, k.IdAccount) AS IdAccount
		,k.IdAccountGroup
		,k.IdRecord AS IdAgent
		,k.AuthenticationToken
		,ae.ExchangeSyncIdCalendar
		,ae.ExchangeSyncIdContactFolder
		,'' AS 'ExchangeSyncSentEmail'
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
						AND a.DateModified >= ISNULL(ae.ExchangeSyncCalendarLastSyncTimeStamp, 0)
					)
				THEN 'Y'
			WHEN @SyncType = 20
				AND EXISTS (
					SELECT a.IdContact
					FROM dbo.Contact a WITH (NOLOCK)
					WHERE a.IdAccountGroup = k.IdAccountGroup
						AND a.IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](k.IdAccountGroup, k.IdAccount)
						AND a.IdAgent = k.IdRecord
						AND a.DateModified >= ISNULL(ae.ExchangeSyncContactFolderLastSyncTimeStamp, 0)
					)
				THEN 'Y'
			ELSE 'N'
			END AS ShouldSyncXcelerateToExchange
		,CASE 
			WHEN @SyncType = 10
				THEN ae.ExchangeSyncCalendarLastModifiedToken
			WHEN @SyncType = 20
				THEN ae.ExchangeSyncContactFolderLastModifiedToken
			ELSE ExchangeSyncSentMailFolderLastModifiedToken
			END AS 'ExchangeSyncLastModifiedToken'
		,k.Email
		,CASE 
			WHEN @SyncType = 10
				THEN ISNULL(ae.ExchangeSyncCalendarLastSyncTimeStamp, '1970/1/1')
			WHEN @SyncType = 20
				THEN ISNULL(ae.ExchangeSyncContactFolderLastSyncTimeStamp, '1970/1/1')
			ELSE ISNULL(ae.ExchangeSyncSentMailFolderLastSyncTimeStamp, '1970/1/1')
			END AS 'ExchangeSyncLastSyncTimeStamp'
	FROM dbo.AppUser k WITH (NOLOCK)
	INNER JOIN AppUser_ExchangeSync ae WITH (NOLOCK) ON ae.IdAppUser = k.IdAppUser
	WHERE k.AuthenticationToken = @AuthenticationToken
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetExchangeSyncAppUserByAuthenticationToken
	TO [crm]