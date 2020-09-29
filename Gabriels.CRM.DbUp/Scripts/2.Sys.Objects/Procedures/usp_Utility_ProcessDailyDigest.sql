SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_ProcessDailyDigest') IS NOT NULL
	DROP PROCEDURE usp_Utility_ProcessDailyDigest
GO

CREATE PROCEDURE [dbo].[usp_Utility_ProcessDailyDigest]
AS
BEGIN
	SELECT a.*
		,ISNULL(b.WebsiteUrl, '') AS WebsiteUrl
		,ISNULL(c.TemplateHeaderLogo, '') AS TemplateHeaderLogo
	FROM (
		SELECT IdAppUser
			,Email
			,FirstName + ' ' + LastName AS AgentName
			,IdAccountGroup
			,AuthenticationToken
			,[dbo].[udf_CRM_GetPrimaryAccount](IdAccountGroup, IdAccount) AS IdAccount
			,CASE 
				WHEN RecordType = 2
					THEN IdAgent
				ELSE ''
				END AS IdAgent
		FROM vw_AppUser_AppUserContexts WITH (NOLOCK)
		WHERE Active = 'Y'
			AND RecordType = 2
			AND (
				(
					IdAccountGroup = 10
					AND IdAccount IN (
						724
						,3989
						)
					)
				OR (
					IdAccountGroup = 170
					AND IdAccount IN (82278)
					)
				OR (
					IdAccountGroup = 10
					AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = 1145
					)
				)
			AND DefaultContext = 1
		) a
	LEFT JOIN Configuration_AccountGroupCRMUrlAssociation b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	LEFT JOIN Configuration_Feature c WITH (NOLOCK) ON a.IdAccount = c.IdAccount
		AND a.IdAccountGroup = c.IdAccountGroup
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_ProcessDailyDigest
	TO [crm]