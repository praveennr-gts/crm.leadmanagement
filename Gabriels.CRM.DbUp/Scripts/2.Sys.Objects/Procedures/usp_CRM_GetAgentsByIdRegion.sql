SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAgentsByIdRegion') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetAgentsByIdRegion
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetAgentsByIdRegion] @IdAppUserContext INT
	,@IdRegion INT
	,@SearchTerm VARCHAR(50) = NULL
	,@Count INT = 20
AS
BEGIN
	DECLARE @IdAccountGroup INT
	DECLARE @AccountHierarchy TABLE (
		AccountHierarchy NVARCHAR(300)
		,IdAccountGroup INT
		)

	SELECT @IdAccountGroup = a.IdAccountGroup
	FROM Appuser a WITH (NOLOCK)
	INNER JOIN AppUser_Contexts b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
	WHERE b.IdAppUserContext = @IdAppUserContext

	INSERT INTO @AccountHierarchy (
		AccountHierarchy
		,IdAccountGroup
		)
	SELECT A.AccountHierarchy
		,A.IdAccountGroup
	FROM Cache_ParentAccounts A WITH (NOLOCK)
	INNER JOIN RegionAccountsLink B ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	WHERE A.IdAccountGroup = @IdAccountGroup
		AND B.IdRegion = @IdRegion

	SELECT DISTINCT TOP (@Count) b.IdRecord AS IdAgent
		,b.FirstName + ' ' + b.LastName AS AgentName
		,b.IdAppUser
	FROM Cache_agent a WITH (NOLOCK)
	INNER JOIN Appuser b WITH (NOLOCK) ON a.IdAgent = b.IdRecord
		AND a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	INNER JOIN Cache_ParentAccounts c WITH (NOLOCK) ON a.IdAccountGroup = c.IdAccountGroup
		AND a.IdAccount = c.IdAccount
	LEFT JOIN @AccountHierarchy AH ON AH.IdAccountGroup = C.IdAccountGroup
	WHERE c.AccountHierarchy LIKE AH.AccountHierarchy + '%'
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR b.FirstName + ' ' + b.LastName LIKE '%' + @SearchTerm + '%'
			)
		AND RecordType = 2
		AND Active = 'Y'
	ORDER BY b.FirstName + ' ' + b.LastName
END
GO
GRANT EXEC
	ON [dbo].usp_CRM_GetAgentsByIdRegion
	TO [crm]