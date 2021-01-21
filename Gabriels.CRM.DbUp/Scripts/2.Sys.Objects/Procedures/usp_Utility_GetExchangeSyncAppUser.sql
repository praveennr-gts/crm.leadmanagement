SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_GetExchangeSyncAppUser] @SyncType INT = 10
	,-- 10 Calendar, 20 Contact, 30 Sent Email
	@SyncProviderType INT = 1
	,@IsInitSync BIT = 0
AS
BEGIN
	IF @SyncType = 10
		SELECT k.IdAppUser
			,IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) AS IdAccount
			,CASE RecordType
				WHEN 2
					THEN IdAgent
				WHEN 3
					THEN ''
				END AS IdAgent
			,AuthenticationToken
			,CASE 
				WHEN EXISTS (
						SELECT a.IdCalendarEvent
						FROM dbo.CalendarEvent a WITH (NOLOCK)
						INNER JOIN dbo.vw_AppUser_AppUserContexts au WITH (NOLOCK) ON a.IdAppUser = au.IdAppUser
						LEFT JOIN dbo.Contact c WITH (NOLOCK) ON a.IdContact = c.IdContact
						WHERE au.IdAccountGroup = k.IdAccountGroup
							AND au.IdAccount = k.IdAccount
							AND au.DefaultContext = 1
							AND dbo.udf_IsUserAuthorized(au.IdAppUser, 'exchange-sync') = 1
							AND a.IdAppUser = k.IdAppUser
							AND (
								c.IdAgent = k.IdAgent -- Admin created lead event
								OR (
									a.IsPrivate = 'N'
									AND ISNULL(a.IdLead, 0) = 0
									) -- Admin created public event without lead
								)
							AND (
								(
									a.DateModified >= ae.ExchangeSyncCalendarLastSyncTimeStamp
									AND @SyncProviderType = 1
									)
								OR (
									a.DateModified >= ae.ExchangeServerSyncCalendarLastSyncTimeStamp
									AND @SyncProviderType = 3
									)
								)
						)
					THEN 'Y'
				ELSE 'N'
				END AS ShouldSyncXcelerateToExchange
			,CASE 
				WHEN @SyncProviderType = 1
					THEN ISNULL(ae.ExchangeSyncCalendarLastSyncTimeStamp, '1970/1/1')
				ELSE ISNULL(ae.ExchangeServerSyncCalendarLastSyncTimeStamp, '1970/1/1')
				END AS 'ExchangeSyncLastSyncTimeStamp'
		FROM dbo.vw_AppUser_AppUserContexts k WITH (NOLOCK)
		INNER JOIN dbo.AppUser_ExchangeSync ae WITH (NOLOCK) ON k.IdAppUser = ae.IdAppUser
		WHERE (
				(
					@SyncProviderType = 1
					AND ae.ExchangeSyncEnabled = 1
					AND (
						(
							@IsInitSync = 1
							AND ISNULL(ae.ExchangeSyncCalendarLastModifiedToken, '') = ''
							)
						OR (
							@IsInitSync = 0
							AND ISNULL(ae.ExchangeSyncCalendarLastModifiedToken, '') <> ''
							)
						)
					)
				OR (
					ExchangeServerSyncEnabled = 1
					AND @SyncProviderType = 3
					AND (
						(
							@IsInitSync = 1
							AND ISNULL(ae.ExchangeServerSyncCalendarLastModifiedToken, '') = ''
							)
						OR (
							@IsInitSync = 0
							AND ISNULL(ae.ExchangeServerSyncCalendarLastModifiedToken, '') <> ''
							)
						)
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
			AND k.DefaultContext = 1
			AND (
				ISNULL(ae.ExchangeSyncRefreshToken, '') <> ''
				OR ISNULL(ae.ExchangeSyncAccessToken, '') <> ''
				)

	IF @SyncType = 20
		SELECT k.IdAppUser
			,IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) AS IdAccount
			,CASE RecordType
				WHEN 2
					THEN IdAgent
				WHEN 3
					THEN ''
				END AS IdAgent
			,AuthenticationToken
			,CASE 
				WHEN EXISTS (
						SELECT a.IdContact
						FROM dbo.Contact a
						WHERE a.IdAccountGroup = k.IdAccountGroup
							AND a.IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](k.IdAccountGroup, k.IdAccount)
							AND a.IdAgent = k.IdAgent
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
					THEN ISNULL(ae.ExchangeSyncContactFolderLastSyncTimeStamp, '1970/1/1')
				ELSE ISNULL(ae.ExchangeServerSyncContactFolderLastSyncTimeStamp, '1970/1/1')
				END AS 'ExchangeSyncLastSyncTimeStamp'
		FROM dbo.vw_AppUser_AppUserContexts k WITH (NOLOCK)
		INNER JOIN dbo.AppUser_ExchangeSync ae WITH (NOLOCK) ON k.IdAppUser = ae.IdAppUser
		WHERE (
				(
					@SyncProviderType = 1
					AND ae.ExchangeSyncEnabled = 1
					AND (
						(
							@IsInitSync = 1
							AND ISNULL(ae.ExchangeSyncContactFolderLastModifiedToken, '') = ''
							)
						OR (
							@IsInitSync = 0
							AND ISNULL(ae.ExchangeSyncContactFolderLastModifiedToken, '') <> ''
							)
						)
					)
				OR (
					ExchangeServerSyncEnabled = 1
					AND @SyncProviderType = 3
					AND (
						(
							@IsInitSync = 1
							AND ISNULL(ae.ExchangeServerSyncContactFolderLastModifiedToken, '') = ''
							)
						OR (
							@IsInitSync = 0
							AND ISNULL(ae.ExchangeServerSyncContactFolderLastModifiedToken, '') <> ''
							)
						)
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
			AND k.DefaultContext = 1
			AND (
				ISNULL(ae.ExchangeSyncRefreshToken, '') <> ''
				OR ISNULL(ae.ExchangeSyncAccessToken, '') <> ''
				)

	IF @SyncType = 30
		SELECT k.IdAppUser
			,IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) AS IdAccount
			,CASE RecordType
				WHEN 2
					THEN IdAgent
				WHEN 3
					THEN ''
				END AS IdAgent
			,AuthenticationToken
			,'' AS 'ExchangeSyncSentEmail'
			,'N' AS ShouldSyncXcelerateToExchange
			,CASE 
				WHEN @SyncProviderType = 1
					THEN ISNULL(ae.ExchangeSyncSentMailFolderLastSyncTimeStamp, '1970/1/1')
				ELSE ISNULL(ae.ExchangeServerSyncSentMailFolderLastSyncTimeStamp, '1970/1/1')
				END AS 'ExchangeSyncLastSyncTimeStamp'
		FROM dbo.vw_AppUser_AppUserContexts k WITH (NOLOCK)
		INNER JOIN dbo.AppUser_ExchangeSync ae WITH (NOLOCK) ON k.IdAppUser = ae.IdAppUser
		WHERE (
				(
					@SyncProviderType = 1
					AND ae.ExchangeSyncEnabled = 1
					AND (
						(
							@IsInitSync = 1
							AND ISNULL(ae.ExchangeSyncSentMailFolderLastModifiedToken, '') = ''
							)
						OR (
							@IsInitSync = 0
							AND ISNULL(ae.ExchangeSyncSentMailFolderLastModifiedToken, '') <> ''
							)
						)
					)
				OR (
					ExchangeServerSyncEnabled = 1
					AND @SyncProviderType = 3
					AND (
						(
							@IsInitSync = 1
							AND ISNULL(ae.ExchangeServerSyncSentMailFolderLastModifiedToken, '') = ''
							)
						OR (
							@IsInitSync = 0
							AND ISNULL(ae.ExchangeServerSyncSentMailFolderLastModifiedToken, '') <> ''
							)
						)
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
			AND k.DefaultContext = 1
			AND (
				ISNULL(ae.ExchangeSyncRefreshToken, '') <> ''
				OR ISNULL(ae.ExchangeSyncAccessToken, '') <> ''
				)

	IF @SyncType = 40
		SELECT k.IdAppUser
			,IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) AS IdAccount
			,CASE RecordType
				WHEN 2
					THEN IdAgent
				WHEN 3
					THEN ''
				END AS IdAgent
			,AuthenticationToken
			,'' AS 'ExchangeSyncInboxEmail'
			,'N' AS ShouldSyncXcelerateToExchange
			,CASE 
				WHEN @SyncProviderType = 1
					THEN ISNULL(ae.ExchangeSyncInboxLastSyncTimeStamp, '1970/1/1')
				ELSE ISNULL(ae.ExchangeServerSyncInboxLastSyncTimeStamp, '1970/1/1')
				END AS 'ExchangeSyncLastSyncTimeStamp'
		FROM dbo.vw_AppUser_AppUserContexts k WITH (NOLOCK)
		INNER JOIN dbo.AppUser_ExchangeSync ae WITH (NOLOCK) ON k.IdAppUser = ae.IdAppUser
		WHERE (
				(
					@SyncProviderType = 1
					AND ae.ExchangeSyncEnabled = 1
					AND (
						(
							@IsInitSync = 1
							AND ISNULL(ae.ExchangeSyncInboxLastModifiedToken, '') = ''
							)
						OR (
							@IsInitSync = 0
							AND ISNULL(ae.ExchangeSyncInboxLastModifiedToken, '') <> ''
							)
						)
					)
				OR (
					ExchangeServerSyncEnabled = 1
					AND @SyncProviderType = 3
					AND (
						(
							@IsInitSync = 1
							AND ISNULL(ae.ExchangeServerSyncInboxLastModifiedToken, '') = ''
							)
						OR (
							@IsInitSync = 0
							AND ISNULL(ae.ExchangeServerSyncInboxLastModifiedToken, '') <> ''
							)
						)
					)
				)
			AND NOT EXISTS (
				SELECT 1
				FROM dbo.LogFailedExchangeSync WITH (NOLOCK)
				WHERE IdAppuser = ae.IdAppUser
					AND SyncType = 40
					AND SyncProviderType = @SyncProviderType
				)
			AND ae.EnableEmailSync = 1
			AND k.DefaultContext = 1
			AND (
				ISNULL(ae.ExchangeSyncRefreshToken, '') <> ''
				OR ISNULL(ae.ExchangeSyncAccessToken, '') <> ''
				)
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_GetExchangeSyncAppUser
	TO [crm]