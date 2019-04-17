SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetExchangeSyncAppUser') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetExchangeSyncAppUser
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetExchangeSyncAppUser] @SyncType INT = 10
	,-- 10 Calendar, 20 Contact, 30 Sent Email
	@SyncProviderType INT = 1
AS
BEGIN
	IF @SyncType = 10
		SELECT k.IdAppUser
			,IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) AS IdAccount
			,ae.ExchangeSyncAccessToken AS Email
			,ae.ExchangeSyncRefreshToken
			,CASE RecordType
				WHEN 2
					THEN IdRecord
				WHEN 3
					THEN ''
				END AS IdAgent
			,AuthenticationToken
			,ae.ExchangeSyncIdCalendar
			,ae.ExchangeServerSyncIdCalendar
			,CASE 
				WHEN EXISTS (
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
				ELSE 'N'
				END AS ShouldSyncXcelerateToExchange
			,ae.ExchangeSyncCalendarLastModifiedToken AS ExchangeSyncLastModifiedToken
			,ae.ExchangeServerSyncCalendarLastModifiedToken AS ExchangeServerSyncLastModifiedToken
			,ISNULL(ae.ExchangeSyncCalendarLastSyncTimeStamp, '1970/1/1') AS ExchangeSyncLastSyncTimeStamp
			,ISNULL(ae.ExchangeServerSyncCalendarLastSyncTimeStamp, '1970/1/1') AS ExchangeServerSyncLastSyncTimeStamp
		FROM dbo.AppUser k WITH (NOLOCK)
		INNER JOIN dbo.AppUser_ExchangeSync ae WITH (NOLOCK) ON k.IdAppUser = ae.IdAppUser
		WHERE (
				(
					@SyncProviderType = 1
					AND ae.ExchangeSyncEnabled = 1
					)
				OR (
					ExchangeServerSyncEnabled = 1
					AND @SyncProviderType = 3
					)
				)
			---https://workflow.gabriels.net/browse/CLM-2925 Turn off the user for sync processing
			AND NOT EXISTS (
				SELECT 1
				FROM dbo.LogFailedExchangeSync WITH (NOLOCK)
				WHERE IdAppuser = ae.IdAppUser
					AND SyncType = 10
					AND SyncProviderType = @SyncProviderType
				)
			AND ae.EnableCalendarSync = 1

	IF @SyncType = 20
		SELECT k.IdAppUser
			,IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) AS IdAccount
			,ae.ExchangeSyncAccessToken AS Email
			,ae.ExchangeSyncRefreshToken
			,CASE RecordType
				WHEN 2
					THEN IdRecord
				WHEN 3
					THEN ''
				END AS IdAgent
			,AuthenticationToken
			,ae.ExchangeSyncIdContactFolder
			,ae.ExchangeServerSyncIdContactFolder
			,CASE 
				WHEN EXISTS (
						SELECT a.IdContact
						FROM dbo.Contact a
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
			,ae.ExchangeSyncContactFolderLastModifiedToken AS ExchangeSyncLastModifiedToken
			,ISNULL(ae.ExchangeSyncContactFolderLastSyncTimeStamp, '1970/1/1') AS ExchangeSyncLastSyncTimeStamp
			,ae.ExchangeServerSyncContactFolderLastModifiedToken AS ExchangeServerSyncLastModifiedToken
			,ISNULL(ae.ExchangeServerSyncContactFolderLastSyncTimeStamp, '1970/1/1') AS ExchangeServerSyncLastSyncTimeStamp
		FROM dbo.AppUser k WITH (NOLOCK)
		INNER JOIN dbo.AppUser_ExchangeSync ae WITH (NOLOCK) ON k.IdAppUser = ae.IdAppUser
		WHERE (
				(
					@SyncProviderType = 1
					AND ae.ExchangeSyncEnabled = 1
					)
				OR (
					ExchangeServerSyncEnabled = 1
					AND @SyncProviderType = 3
					)
				)
			--https://workflow.gabriels.net/browse/CLM-2911---Peace SIR - Outlook Integration - Disable Contact Sync
			---https://workflow.gabriels.net/browse/CLM-2925 Turn off the user for sync processing
			AND NOT EXISTS (
				SELECT 1
				FROM dbo.LogFailedExchangeSync WITH (NOLOCK)
				WHERE IdAppuser = ae.IdAppUser
					AND SyncType = 20
					AND SyncProviderType = @SyncProviderType
				)
			AND ae.EnableContactSync = 1

	IF @SyncType = 30
		SELECT k.IdAppUser
			,IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) AS IdAccount
			,ae.ExchangeSyncAccessToken AS Email
			,ae.ExchangeSyncRefreshToken
			,CASE RecordType
				WHEN 2
					THEN IdRecord
				WHEN 3
					THEN ''
				END AS IdAgent
			,AuthenticationToken
			,'' AS 'ExchangeSyncSentEmail'
			,'N' AS ShouldSyncXcelerateToExchange
			,ae.ExchangeSyncSentMailFolderLastModifiedToken AS ExchangeSyncLastModifiedToken
			,ISNULL(ae.ExchangeSyncSentMailFolderLastSyncTimeStamp, '1970/1/1') AS ExchangeSyncLastSyncTimeStamp
			,ae.ExchangeServerSyncSentMailFolderLastModifiedToken AS ExchangeServerSyncLastModifiedToken
			,ISNULL(ae.ExchangeServerSyncSentMailFolderLastSyncTimeStamp, '1970/1/1') AS ExchangeServerSyncLastSyncTimeStamp
		FROM dbo.AppUser k WITH (NOLOCK)
		INNER JOIN dbo.AppUser_ExchangeSync ae WITH (NOLOCK) ON k.IdAppUser = ae.IdAppUser
		WHERE (
				(
					@SyncProviderType = 1
					AND ae.ExchangeSyncEnabled = 1
					)
				OR (
					ExchangeServerSyncEnabled = 1
					AND @SyncProviderType = 3
					)
				)
			AND NOT EXISTS (
				SELECT 1
				FROM dbo.LogFailedExchangeSync WITH (NOLOCK)
				WHERE IdAppuser = ae.IdAppUser
					AND SyncType = 30
					AND SyncProviderType = @SyncProviderType
				)
			AND ae.EnableEmailSync = 1
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetExchangeSyncAppUser
	TO [crm]