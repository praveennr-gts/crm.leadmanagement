SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetGoogleSyncAppUser') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetGoogleSyncAppUser
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetGoogleSyncAppUser] @SyncType INT = 10 -- 10 Calendar, 20 Contact, 30 Email
AS
BEGIN
	IF @SyncType = 10
		SELECT k.IdAppUser
			,IdAccountGroup
			,IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
			,CASE RecordType
				WHEN 2
					THEN IdRecord
				WHEN 3
					THEN ''
				END AS IdAgent
			,AuthenticationToken
			,gb.GoogleSyncAccessToken
			,gb.GoogleSyncIdCalendar
			,CASE 
				WHEN ISNULL(gb.GoogleSyncCalendarLastSyncTimeStamp, '') = ''
					THEN DATEADD(dd, 30, ISNULL(gb.DateCreated, getdate()))
				ELSE gb.GoogleSyncCalendarLastSyncTimeStamp
				END AS 'GoogleSyncCalendarLastSyncTimeStamp'
			,CASE 
				WHEN EXISTS (
						SELECT a.IdCalendarEvent
						FROM dbo.CalendarEvent a
						INNER JOIN dbo.AppUser au ON a.IdAppUser = au.IdAppUser
						LEFT JOIN dbo.Lead b ON a.IdLead = b.IdLead
						LEFT JOIN dbo.Contact c ON b.IdContact = c.IdContact
						WHERE au.IdAccountGroup = k.IdAccountGroup
							AND au.IdAccount = k.IdAccount
							AND (
								a.IdAppUser = k.IdAppUser
								OR (
									dbo.udf_IsUserAuthorized(au.IdAppUser, 'google-sync') = 1
									AND c.IdAgent = k.IdRecord
									) -- Admin created lead event
								OR (
									dbo.udf_IsUserAuthorized(au.IdAppUser, 'google-sync') = 1
									AND a.IsPrivate = 'N'
									AND ISNULL(a.IdLead, 0) = 0
									) -- Admin created public event without lead
								)
							AND a.DateModified >= isnull(gb.GoogleSyncCalendarLastSyncTimeStamp, 0)
						)
					THEN 'Y'
				ELSE 'N'
				END AS ShouldSyncXcelerateToGoogle
			,gb.GoogleSyncCalendarLastModifiedToken AS GoogleSyncLastModifiedToken
		FROM dbo.AppUser k WITH (NOLOCK)
		INNER JOIN dbo.AppUser_GoogleSync gb WITH (NOLOCK) ON k.IdAppUser = gb.IdAppUser
		WHERE gb.GoogleSyncEnabled = 1
			AND gb.GoogleSyncExpirationDate > GETDATE()
			AND gb.GoogleSyncIdCalendar <> ''
			AND gb.EnableCalendarSync = 1

	IF @SyncType = 20
		SELECT k.IdAppUser
			,IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) AS IdAccount
			,CASE RecordType
				WHEN 2
					THEN IdRecord
				WHEN 3
					THEN ''
				END AS IdAgent
			,AuthenticationToken
			,gb.GoogleSyncAccessToken
			,gb.GoogleSyncIdContactFolder
			,CASE 
				WHEN ISNULL(gb.GoogleSyncContactsLastSyncTimeStamp, '') = ''
					THEN NULL
				ELSE gb.GoogleSyncContactsLastSyncTimeStamp
				END AS 'GoogleSyncContactsLastSyncTimeStamp'
			,CASE 
				WHEN EXISTS (
						SELECT a.IdContact
						FROM dbo.Contact a
						WHERE a.IdAccountGroup = k.IdAccountGroup
							AND a.IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](k.IdAccountGroup, k.IdAccount)
							AND a.IdAgent = k.IdRecord
							AND a.DateModified >= ISNULL(gb.GoogleSyncContactsLastSyncTimeStamp, 0)
						)
					THEN 'Y'
				ELSE 'N'
				END AS ShouldSyncXcelerateToGoogle
			,gb.GoogleSyncContactFolderLastModifiedToken AS 'GoogleSyncLastModifiedToken'
		FROM dbo.AppUser k WITH (NOLOCK)
		INNER JOIN dbo.AppUser_GoogleSync gb WITH (NOLOCK) ON k.IdAppUser = gb.IdAppUser
		WHERE gb.GoogleSyncEnabled = 1
			AND gb.GoogleSyncExpirationDate > GETDATE()
			AND gb.GoogleSyncIdContactFolder <> ''
			AND gb.EnableContactSync = 1

	IF @SyncType = 30
		SELECT k.IdAppUser
			,IdAccountGroup
			,dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) AS IdAccount
			,CASE RecordType
				WHEN 2
					THEN IdRecord
				WHEN 3
					THEN ''
				END AS IdAgent
			,AuthenticationToken
			,gb.GoogleSyncAccessToken			
			,CASE 
				WHEN ISNULL(gb.GmailLastSyncTimeStamp, '') = ''
					THEN gb.DateCreated
				ELSE gb.GmailLastSyncTimeStamp 
				END AS 'GmailLastSyncTimeStamp'
			,gb.GmailLastModifiedToken AS 'GoogleSyncLastModifiedToken'
		FROM dbo.AppUser k WITH (NOLOCK)
		INNER JOIN dbo.AppUser_GoogleSync gb WITH (NOLOCK) ON k.IdAppUser = gb.IdAppUser
		WHERE gb.GoogleSyncEnabled = 1
			AND gb.GoogleSyncExpirationDate > GETDATE()
			AND gb.EnableEmailSync = 1
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_GetGoogleSyncAppUser
	TO [crm]
