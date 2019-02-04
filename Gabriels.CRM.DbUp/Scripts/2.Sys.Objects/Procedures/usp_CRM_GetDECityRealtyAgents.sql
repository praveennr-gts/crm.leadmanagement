SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetDECityRealtyAgents') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetDECityRealtyAgents
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetDECityRealtyAgents] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@SearchTerm VARCHAR(50) = NULL
	,@MaxNoOfAgents INT = 50
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebSite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT TOP (@MaxNoOfAgents) CA.IdAgent
		,A.FirstName + ISNULL(' ' + A.LastName, '') AS 'AgentName'
		,a.IdAppUser
	FROM dbo.Appuser A WITH (NOLOCK)
	INNER JOIN dbo.AppUser_RecordType AR WITH (NOLOCK) ON A.RecordType = AR.IdRecordType
	INNER JOIN dbo.Cache_Agent CA WITH (NOLOCK) ON CA.IdAgent = A.IdRecord
		AND A.IdAccountGroup = CA.IdAccountGroup
		AND A.IdAccount = CA.IdAccount
		AND CA.IdWebsite = @IdWebsite
	WHERE A.IdAccountGroup = @IdAccountGroup
		AND A.IdAccount = @IdAccount
		AND A.Active = 'Y'
		AND AR.Name IN (
			'City Realty Consultant'
			,'City Realty Manager'
			)
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR A.FirstName + ISNULL(' ' + A.LastName, '') LIKE '%' + @SearchTerm + '%'
			)

	SELECT Count(*) AS 'TotalNoOfAgent'
	FROM dbo.Appuser A WITH (NOLOCK)
	INNER JOIN dbo.AppUser_RecordType AR WITH (NOLOCK) ON A.RecordType = AR.IdRecordType
	INNER JOIN Cache_Agent CA WITH (NOLOCK) ON CA.IdAgent = a.IdRecord
		AND A.IdAccountGroup = CA.IdAccountGroup
		AND A.IdAccount = CA.IdAccount
		AND CA.IdWebsite = @IdWebsite
	WHERE A.IdAccountGroup = @IdAccountGroup
		AND A.IdAccount = @IdAccount
		AND A.Active = 'Y'
		AND AR.Name IN (
			'City Realty Consultant'
			,'City Realty Manager'
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetDECityRealtyAgents
	TO [crm]