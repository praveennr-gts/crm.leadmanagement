SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetDECityRealtyAgents') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetDECityRealtyAgents
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetDECityRealtyAgents] 
	@IdAppUserContext INT
	,@SearchTerm VARCHAR(50) = NULL
	,@MaxNoOfAgents INT = 50
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebSite
	FROM Cache_ParentAccounts CA  WITH (NOLOCK) 
	INNER JOIN vw_AppUser_AppUserContexts AC WITH (NOLOCK)
	ON CA.IdAccountGroup = AC.IdAccountGroup AND CA.IdAccount = AC.IdAccount  
	WHERE AC.IdAppUserContext = @IdAppUserContext

	SELECT TOP (@MaxNoOfAgents) AC.IdAgent
		,AC.FirstName + ISNULL(' ' + AC.LastName, '') AS 'AgentName'
		,AC.IdAppUser
		,[dbo].[udf_CRM_GetPrimaryAccount](AC.IdAccountGroup, AC.IdAccount) AS IdAccount
		,AC.IdAccountGroup
		,AC.AccountHierarchy 
	FROM dbo.vw_AppUser_AppUserContexts AC WITH (NOLOCK)
	INNER JOIN dbo.AppUser_Context_Roles AR WITH (NOLOCK) ON AC.IdAppUserContext = AR.IdAppUserContext
	INNER JOIN dbo.Roles R WITH (NOLOCK) ON AR.IdRole = R.IdRole
	LEFT JOIN dbo.Cache_Agent CA WITH (NOLOCK) ON CA.IdAgent = AC.IdAgent
		AND AC.IdAccountGroup = CA.IdAccountGroup
		AND AC.IdAccount = CA.IdAccount
		AND CA.IdWebsite = @IdWebsite
	WHERE R.IdWebsite = @IdWebsite
		AND AC.Active = 'Y'
		AND R.RoleName IN('City Realty Consultant','City Realty Manager')			
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR AC.FirstName + ISNULL(' ' + AC.LastName, '') LIKE '%' + @SearchTerm + '%'
			)
		AND CA.IdAgent IS NOT NULL

	SELECT Count(*) AS 'TotalNoOfAgent'
	FROM dbo.vw_AppUser_AppUserContexts AC 
	INNER JOIN dbo.AppUser_Context_Roles AR WITH (NOLOCK) ON AC.IdAppUserContext = AR.IdAppUserContext
	INNER JOIN dbo.Roles R WITH (NOLOCK) ON AR.IdRole = R.IdRole
	LEFT JOIN Cache_Agent CA WITH (NOLOCK) ON CA.IdAgent = AC.IdAgent
		AND AC.IdAccountGroup = CA.IdAccountGroup
		AND AC.IdAccount = CA.IdAccount
		AND CA.IdWebsite = @IdWebsite
	WHERE R.IdWebsite = @IdWebsite
		AND AC.Active = 'Y'
		AND R.RoleName IN('City Realty Consultant','City Realty Manager')
		AND CA.IdAgent IS NOT NULL
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetDECityRealtyAgents
	TO [crm]