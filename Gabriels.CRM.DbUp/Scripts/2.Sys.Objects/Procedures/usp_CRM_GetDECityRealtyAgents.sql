SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetDECityRealtyUsers') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetDECityRealtyUsers
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetDECityRealtyUsers] @IdAppUserContext INT
	,@SearchTerm VARCHAR(50) = NULL
	,@MaxNoOfAgents INT = 50
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebSite
	FROM Cache_ParentAccounts CA WITH (NOLOCK)
	INNER JOIN vw_AppUser_AppUserContexts AC WITH (NOLOCK) ON CA.IdAccountGroup = AC.IdAccountGroup
		AND CA.IdAccount = AC.IdAccount
	WHERE AC.IdAppUserContext = @IdAppUserContext

	SELECT TOP (@MaxNoOfAgents) 
		CASE 
			WHEN AC.RecordType = 2
				THEN AC.IdAgent
			END AS IdAgent
		,AC.FirstName + ISNULL(' ' + AC.LastName, '') AS 'AgentName'
		,AC.IdAppUser
		,AC.IdAccount
		,AC.IdAccountGroup
		,AC.AccountHierarchy
	FROM dbo.vw_AppUser_AppUserContexts AC WITH (NOLOCK)
	INNER JOIN dbo.AppUser_Context_Roles AR WITH (NOLOCK) ON AC.IdAppUserContext = AR.IdAppUserContext
	INNER JOIN dbo.Roles R WITH (NOLOCK) ON AR.IdRole = R.IdRole
	WHERE R.IdWebsite = @IdWebsite
		AND AC.Active = 'Y'
		AND AC.DefaultContext = 1
		AND R.RoleName IN (
			'City Realty Consultant'
			,'City Realty Manager'
			)
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR AC.FirstName + ISNULL(' ' + AC.LastName, '') LIKE '%' + @SearchTerm + '%'
			)

	SELECT COUNT(*) AS 'TotalNoOfAgent'
	FROM dbo.vw_AppUser_AppUserContexts AC WITH (NOLOCK)
	INNER JOIN dbo.AppUser_Context_Roles AR WITH (NOLOCK) ON AC.IdAppUserContext = AR.IdAppUserContext
	INNER JOIN dbo.Roles R WITH (NOLOCK) ON AR.IdRole = R.IdRole
	WHERE R.IdWebsite = @IdWebsite
		AND AC.Active = 'Y'
		AND AC.DefaultContext = 1
		AND R.RoleName IN (
			'City Realty Consultant'
			,'City Realty Manager'
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetDECityRealtyUsers
	TO [crm]