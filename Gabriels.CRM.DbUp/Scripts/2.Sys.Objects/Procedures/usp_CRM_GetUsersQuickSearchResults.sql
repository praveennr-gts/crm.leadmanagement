SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetUsersQuickSearchResults') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetUsersQuickSearchResults
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetUsersQuickSearchResults] @IdAppUserContext INT
	,@SearchTerm VARCHAR(30)
	,@ResultCount INT = 5
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(30)
		,@IdWebsite INT
		,@AccountHierarchy NVARCHAR(200)

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = CASE 
			WHEN Recordtype = 2
				THEN IdAgent
			ELSE NULL
			END
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.vw_AppUser_AppUserContexts  WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts  WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT TOP (@ResultCount) a.FirstName + ' ' + a.LastName + ', ' + a.Email AS Title
		,'' AS Subtitle
		,a.IdAppUser AS Id
	FROM dbo.vw_AppUser_AppUserContexts a  WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND (
			dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
			OR @IdAccount = 0
			OR AccountHierarchy LIKE @AccountHierarchy+'%'
			)
		AND (
			a.FirstName LIKE '%' + @SearchTerm + '%'
			OR a.LastName LIKE '%' + @SearchTerm + '%'
			)
		AND Active = 'Y'
		AND 1 = CASE 
			WHEN ISNULL(@IdAgent, '') = ''
				THEN 1
			ELSE 0
			END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetUsersQuickSearchResults
	TO [crm]