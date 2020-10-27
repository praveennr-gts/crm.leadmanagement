SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetDEClearingCenterAgents') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetDEClearingCenterAgents
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetDEClearingCenterAgents] @IdAppUserContext INT
	,@SearchTerm VARCHAR(50) = NULL
	,@MaxNoOfAgents INT = 50
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebSite
	FROM Cache_ParentAccounts CA WITH (NOLOCK)
	INNER JOIN AppUser_Contexts AC WITH (NOLOCK) ON CA.IdAccountGroup = AC.IdAccountGroup
		AND CA.IdAccount = AC.IdAccount
	WHERE AC.IdAppUserContext = @IdAppUserContext

	SELECT TOP (@MaxNoOfAgents) CASE 
			WHEN A.RecordType = 2
				THEN A.IdAgent
			END AS IdAgent
		,A.FirstName + ISNULL(' ' + A.LastName, '') AS 'AgentName'
		,A.IdAppUser
		,A.IdAccount
		,A.IdAccountGroup
		,A.AccountHierarchy
	FROM dbo.[vw_AppUser_AppUserContexts] A WITH (NOLOCK)
	INNER JOIN dbo.AppUser_Context_Roles AR WITH (NOLOCK) ON A.IdAppUserContext = AR.IdAppUserContext
	INNER JOIN dbo.Roles R WITH (NOLOCK) ON AR.IdRole = R.IdRole	
	WHERE R.IdWebsite = @IdWebsite
		AND A.Active = 'Y'
		AND A.DefaultContext = 1
		AND R.RoleName IN (
			'Clearing Center Consultant'
			,'Clearing Center Manager'
			)
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR A.FirstName + ISNULL(' ' + A.LastName, '') LIKE '%' + @SearchTerm + '%'
			)

	SELECT Count(*) AS 'TotalNoOfAgent'
	FROM dbo.vw_AppUser_AppUserContexts A WITH (NOLOCK)
	INNER JOIN dbo.AppUser_Context_Roles AR WITH (NOLOCK) ON A.IdAppUserContext = AR.IdAppUserContext
	INNER JOIN dbo.Roles R WITH (NOLOCK) ON AR.IdRole = R.IdRole	
	WHERE R.IdWebsite = @IdWebsite
		AND A.Active = 'Y'
		AND A.DefaultContext = 1
		AND R.RoleName IN (
			'Clearing Center Consultant'
			,'Clearing Center Manager'
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetDEClearingCenterAgents
	TO [crm]