SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetDECityRealtyAndClearingCenterUsers') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetDECityRealtyAndClearingCenterUsers
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetDECityRealtyAndClearingCenterUsers] @IdAppUserContext INT
	,@SearchTerm VARCHAR(50) = NULL
	,@MaxNoOfAgents INT = 50
AS
BEGIN
	DECLARE @IdWebsite INT
		,@RoleName VARCHAR(255)
	DECLARE @Roles TABLE (IdRole INT)

	SELECT @IdWebsite = IdWebSite
	FROM Cache_ParentAccounts CA WITH (NOLOCK)
	INNER JOIN AppUser_Contexts AC WITH (NOLOCK) ON CA.IdAccountGroup = AC.IdAccountGroup
		AND CA.IdAccount = AC.IdAccount
	WHERE AC.IdAppUserContext = @IdAppUserContext

	SELECT @RoleName = RoleName
	FROM dbo.AppUser_Context_Roles AC
	INNER JOIN dbo.Roles R ON AC.IdRole = R.IdRole
	WHERE AC.IdAppUserContext = @IdAppUserContext

	IF (@RoleName = 'City Realty Manager')
		INSERT INTO @Roles
		SELECT IdRole
		FROM Roles
		WHERE IdWebsite = @IdWebsite
			AND RoleName IN (
				'City Realty Consultant'
				,'City Realty Manager'
				)
	ELSE IF (
			@RoleName NOT IN (
				'City Realty Consultant'
				,'Clearing Center Consultant'
				)
			)
		INSERT INTO @Roles
		SELECT IdRole
		FROM Roles
		WHERE IdWebsite = @IdWebsite
			AND RoleName IN (
				'City Realty Consultant'
				,'City Realty Manager'
				,'Clearing Center Manager'
				,'Clearing Center Consultant'
				)

	SELECT TOP (@MaxNoOfAgents) A.IdRecord AS IdAgent
		,A.FirstName + ISNULL(' ' + A.LastName, '') AS 'AgentName'
		,A.IdAppUser
		,[dbo].[udf_CRM_GetPrimaryAccount](A.IdAccountGroup, A.IdAccount) AS IdAccount
		,A.IdAccountGroup
		,A.AccountHierarchy
	FROM dbo.Appuser A WITH (NOLOCK)
	INNER JOIN dbo.AppUser_Contexts AC WITH (NOLOCK) ON A.IdAppUser = AC.IdAppUser
	INNER JOIN dbo.AppUser_Context_Roles AR WITH (NOLOCK) ON AC.IdAppUserContext = AR.IdAppUserContext
	INNER JOIN @Roles R ON AR.IdRole = R.IdRole
	LEFT JOIN dbo.Cache_Agent CA WITH (NOLOCK) ON CA.IdAgent = A.IdRecord
		AND A.IdAccountGroup = CA.IdAccountGroup
		AND A.IdAccount = CA.IdAccount
		AND CA.IdWebsite = @IdWebsite
	WHERE A.Active = 'Y'
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR A.FirstName + ISNULL(' ' + A.LastName, '') LIKE '%' + @SearchTerm + '%'
			)

	SELECT Count(*) AS 'TotalNoOfAgent'
	FROM dbo.Appuser A WITH (NOLOCK)
	INNER JOIN dbo.AppUser_Contexts AC WITH (NOLOCK) ON A.IdAppUser = AC.IdAppUser
	INNER JOIN dbo.AppUser_Context_Roles AR WITH (NOLOCK) ON AC.IdAppUserContext = AR.IdAppUserContext
	INNER JOIN @Roles R ON AR.IdRole = R.IdRole
	LEFT JOIN Cache_Agent CA WITH (NOLOCK) ON CA.IdAgent = a.IdRecord
		AND A.IdAccountGroup = CA.IdAccountGroup
		AND A.IdAccount = CA.IdAccount
		AND CA.IdWebsite = @IdWebsite
	WHERE A.Active = 'Y'
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR A.FirstName + ISNULL(' ' + A.LastName, '') LIKE '%' + @SearchTerm + '%'
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetDECityRealtyAndClearingCenterUsers
	TO [crm]