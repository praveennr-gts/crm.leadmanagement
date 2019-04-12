
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


IF OBJECT_ID('usp_Utility_GetExchangeSyncAppUser') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetExchangeSyncAppUser
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetExchangeSyncAppUser] @SyncType INT = 10 -- 10 Calendar, 20 Contact, 30 Sent Email
AS
BEGIN
	IF @SyncType = 10
		SELECT k.IdAppUser
			,IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) AS IdAccount
			,
			--k.Email,
			ae.ExchangeSyncAccessToken AS Email
			,CASE RecordType
				WHEN 2
					THEN IdRecord
				WHEN 3
					THEN ''
				END AS IdAgent
			,AuthenticationToken
			,ae.ExchangeSyncIdCalendar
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
							AND a.DateModified >= ISNULL(ae.ExchangeSyncCalendarLastSyncTimeStamp, 0)
						)
					THEN 'Y'
				ELSE 'N'
				END AS ShouldSyncXcelerateToExchange
			,ae.ExchangeSyncCalendarLastModifiedToken AS ExchangeSyncLastModifiedToken
			,ISNULL(ae.ExchangeSyncCalendarLastSyncTimeStamp, '1970/1/1') AS ExchangeSyncLastSyncTimeStamp
		FROM dbo.AppUser k WITH (NOLOCK)
		INNER JOIN dbo.AppUser_ExchangeSync ae WITH (NOLOCK) ON k.IdAppUser = ae.IdAppUser
		WHERE ---ae.ExchangeSyncIdCalendar <> '' AND
			ae.ExchangeSyncEnabled = 'Y'
			---https://workflow.gabriels.net/browse/CLM-2925 Turn off the user for sync processing
			AND NOT EXISTS (
				SELECT 1
				FROM dbo.LogFailedExchangeSync WITH (NOLOCK)
				WHERE IdAppuser = ae.IdAppUser
					AND SyncType = 10
				)

	IF @SyncType = 20
		SELECT k.IdAppUser
			,IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) AS IdAccount
			,
			--k.Email, 		
			ae.ExchangeSyncAccessToken AS Email
			,CASE RecordType
				WHEN 2
					THEN IdRecord
				WHEN 3
					THEN ''
				END AS IdAgent
			,AuthenticationToken
			,ae.ExchangeSyncIdContactFolder
			,CASE 
				WHEN EXISTS (
						SELECT a.IdContact
						FROM dbo.Contact a
						WHERE a.IdAccountGroup = k.IdAccountGroup
							AND a.IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](k.IdAccountGroup, k.IdAccount)
							AND a.IdAgent = k.IdRecord
							AND a.DateModified >= ISNULL(ae.ExchangeSyncContactFolderLastSyncTimeStamp, 0)
						)
					THEN 'Y'
				ELSE 'N'
				END AS ShouldSyncXcelerateToExchange
			,ae.ExchangeSyncContactFolderLastModifiedToken AS ExchangeSyncLastModifiedToken
			,ISNULL(ae.ExchangeSyncContactFolderLastSyncTimeStamp, '1970/1/1') AS ExchangeSyncLastSyncTimeStamp
		FROM dbo.AppUser k WITH (NOLOCK)
		INNER JOIN dbo.AppUser_ExchangeSync ae WITH (NOLOCK) ON k.IdAppUser = ae.IdAppUser
		WHERE --ae.ExchangeSyncIdContactFolder <> '' AND 
			ae.ExchangeSyncEnabled = 'Y'
			--https://workflow.gabriels.net/browse/CLM-2911---Peace SIR - Outlook Integration - Disable Contact Sync
			AND 1 = CASE 
				WHEN k.IdAccountGroup = 10
					AND [dbo].[udf_CRM_GetPrimaryAccount](k.IdAccountGroup, k.IdAccount) = 82809
					THEN 0
				ELSE 1
				END
			---https://workflow.gabriels.net/browse/CLM-2925 Turn off the user for sync processing
			AND NOT EXISTS (
				SELECT 1
				FROM dbo.LogFailedExchangeSync WITH (NOLOCK)
				WHERE IdAppuser = ae.IdAppUser
					AND SyncType = 20
				)
			AND 1 = CASE 
				WHEN (
						(
							k.IdAccountGroup <> 170
							AND k.IdAppUser <> 1135
							)
						OR k.IdAppUser = 2880
						)
					THEN 1 --Skip all HG Christie
				WHEN k.IdAppUser = 1135
					THEN 1
				ELSE 0
				END

	IF @SyncType = 30
		SELECT k.IdAppUser
			,IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) AS IdAccount
			,
			--k.Email, 		
			ae.ExchangeSyncAccessToken AS Email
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
		FROM dbo.AppUser k WITH (NOLOCK)
		INNER JOIN dbo.AppUser_ExchangeSync ae WITH (NOLOCK) ON k.IdAppUser = ae.IdAppUser
		WHERE ae.ExchangeSyncEnabled = 'Y'
			AND (
				k.IdAppUser IN (
					2880
					,1174
					,826
					,1137
					,1135
					,3148
					,3149
					,6242
					)
				OR (
					k.IdAccountGroup = 170
					AND [dbo].[udf_CRM_GetPrimaryAccount](k.IdAccountGroup, k.IdAccount) = 82278
					)
				)
			AND NOT EXISTS (
				SELECT 1
				FROM dbo.LogFailedExchangeSync WITH (NOLOCK)
				WHERE IdAppuser = ae.IdAppUser
					AND SyncType = 30
				)
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_GetExchangeSyncAppUser
	TO [crm]