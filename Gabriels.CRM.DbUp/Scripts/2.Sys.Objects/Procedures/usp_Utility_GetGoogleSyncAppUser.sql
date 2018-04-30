SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetGoogleSyncAppUser') IS NOT NULL
    DROP PROCEDURE usp_Utility_GetGoogleSyncAppUser
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetGoogleSyncAppUser]
	@SyncType INT = 10, -- 10 Calendar, 20 Contact
	@LastSync AS DATETIME = NULL
AS
BEGIN
	SELECT 
		k.IdAppUser, 
		IdAccountGroup, 
		IdAccount=dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup,IdAccount),
		CASE RecordType WHEN  2 THEN IdRecord WHEN 3 THEN '' END AS IdAgent, 
		AuthenticationToken, 
		b.GoogleSyncAccessToken, 
		b.GoogleSyncIdCalendar,
		CASE WHEN EXISTS (SELECT 
				a.IdCalendarEvent
			FROM dbo.CalendarEvent a
				INNER JOIN dbo.AppUser au
					ON a.IdAppUser=au.IdAppUser
				LEFT JOIN dbo.Lead b
					ON a.IdLead = b.IdLead
				LEFT JOIN dbo.Contact c
					ON b.IdContact = c.IdContact
			WHERE au.IdAccountGroup = k.IdAccountGroup
				AND au.IdAccount = k.IdAccount
				AND (a.IdAppUser = k.IdAppUser					
						OR (dbo.udf_IsUserAuthorized(au.IdAppUser, 'google-sync') = 1 AND c.IdAgent = k.IdRecord) -- Admin created lead event
						OR (dbo.udf_IsUserAuthorized(au.IdAppUser, 'google-sync') = 1 AND a.IsPrivate = 'N' AND ISNULL(a.IdLead, 0) = 0) -- Admin created public event without lead
					)
				AND a.DateModified >= isnull(@LastSync,0)
		) THEN 'Y' ELSE 'N' END AS ShouldSyncXcelerateToGoogle,
		b.GoogleSyncCalendarLastModifiedToken AS GoogleSyncLastModifiedToken
	FROM dbo.AppUser k
	INNER JOIN dbo.AppUser_GoogleSync b ON k.IdAppUser = b.IdAppUser
	WHERE b.GoogleSyncEnabled = 'Y' AND b.GoogleSyncExpirationDate > GETDATE() AND b.GoogleSyncIdCalendar <> ''
END
GO

GRANT EXEC ON [dbo].[usp_Utility_GetGoogleSyncAppUser] TO [crm]