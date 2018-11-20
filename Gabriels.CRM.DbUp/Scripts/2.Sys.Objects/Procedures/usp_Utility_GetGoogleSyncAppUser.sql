SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetGoogleSyncAppUser') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetGoogleSyncAppUser
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetGoogleSyncAppUser] @SyncType INT = 10 -- 10 Calendar, 20 Contact
AS
BEGIN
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
	WHERE gb.GoogleSyncEnabled = 'Y'
		AND gb.GoogleSyncExpirationDate > GETDATE()
		AND gb.GoogleSyncIdCalendar <> ''
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetGoogleSyncAppUser
	TO [crm]