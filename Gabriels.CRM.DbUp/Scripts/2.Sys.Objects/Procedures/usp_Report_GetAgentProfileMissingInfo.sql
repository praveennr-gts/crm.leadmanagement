SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetAgentProfileMissingInfo') IS NOT NULL
	DROP PROCEDURE usp_Report_GetAgentProfileMissingInfo
GO

CREATE PROCEDURE [dbo].[usp_Report_GetAgentProfileMissingInfo]
AS
BEGIN
	CREATE TABLE #TEMP (
		Name VARCHAR(300)
		,ContactPhone VARCHAR(300)
		,ContactEmail VARCHAR(300)
		,LeadNotificationPreference VARCHAR(300)
		)

	INSERT INTO #TEMP
	SELECT FirstName + ' ' + LastName
		,ContactMobile
		,ContactEmail
		,IdNotificationPreference
	FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAccount IN (
			SELECT IdAccount
			FROM Cache_ParentAccounts
			WHERE IdWebsite = 452
			)

	SELECT Name
		,ContactPhone
		,ContactEmail
		,CASE 
			WHEN (LeadNotificationPreference = 1)
				THEN 'Email'
			WHEN (LeadNotificationPreference = 2)
				THEN 'Phone'
			WHEN (LeadNotificationPreference = 3)
				THEN 'Both'
			ELSE ''
			END AS LeadNotificationPreference
	FROM #TEMP
	WHERE ContactPhone = ''
		OR ContactEmail = ''
		OR ContactPhone IS NULL
		OR ContactEmail IS NULL
END
GO

GRANT EXEC
	ON [dbo].[usp_Report_GetAgentProfileMissingInfo]
	TO [crm]