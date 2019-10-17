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
	FROM Cache_ParentAccounts CA  WITH (NOLOCK) 
	INNER JOIN AppUser_Contexts AC WITH (NOLOCK)
	ON CA.IdAccountGroup = AC.IdAccountGroup AND CA.IdAccount = AC.IdAccount  
	WHERE AC.IdAppUserContext = @IdAppUserContext

	SELECT TOP (@MaxNoOfAgents) A.IdRecord AS IdAgent
		,A.FirstName + ISNULL(' ' + A.LastName, '') AS 'AgentName'
		,A.IdAppUser
		,[dbo].[udf_CRM_GetPrimaryAccount](A.IdAccountGroup, A.IdAccount) AS IdAccount
		,A.IdAccountGroup
		,A.IdAccountHierarchy 
	FROM dbo.Appuser A WITH (NOLOCK)
	INNER JOIN dbo.AppUser_Contexts AC WITH (NOLOCK) ON A.IdAppUser = AC.IdAppUser
	INNER JOIN dbo.AppUser_Context_Roles AR WITH (NOLOCK) ON AC.IdAppUserContext = AR.IdAppUserContext
	INNER JOIN dbo.Roles R WITH (NOLOCK) ON AR.IdRole = R.IdRole
	LEFT JOIN dbo.Cache_Agent CA WITH (NOLOCK) ON CA.IdAgent = A.IdRecord
		AND A.IdAccountGroup = CA.IdAccountGroup
		AND A.IdAccount = CA.IdAccount
		AND CA.IdWebsite = @IdWebsite		
	WHERE R.IdWebsite = @IdWebsite
		AND A.Active = 'Y'
		AND R.RoleName IN('Clearing Center Consultant','Clearing Center Manager')
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR A.FirstName + ISNULL(' ' + A.LastName, '') LIKE '%' + @SearchTerm + '%'
			)
		AND CA.IdAgent IS NOT NULL

	SELECT Count(*) AS 'TotalNoOfAgent'
	FROM dbo.Appuser A WITH (NOLOCK)
	INNER JOIN dbo.AppUser_Contexts AC WITH (NOLOCK) ON A.IdAppUser = AC.IdAppUser
	INNER JOIN dbo.AppUser_Context_Roles AR WITH (NOLOCK) ON AC.IdAppUserContext = AR.IdAppUserContext
	INNER JOIN dbo.Roles R WITH (NOLOCK) ON AR.IdRole = R.IdRole
	INNER JOIN Cache_Agent CA WITH (NOLOCK) ON CA.IdAgent = a.IdRecord
		AND A.IdAccountGroup = CA.IdAccountGroup
		AND A.IdAccount = CA.IdAccount
		AND CA.IdWebsite = @IdWebsite
	WHERE R.IdWebsite = @IdWebsite
		AND A.Active = 'Y'
		AND R.RoleName IN('Clearing Center Consultant','Clearing Center Manager')
		AND CA.IdAgent IS NOT NULL
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetDEClearingCenterAgents
	TO [crm]