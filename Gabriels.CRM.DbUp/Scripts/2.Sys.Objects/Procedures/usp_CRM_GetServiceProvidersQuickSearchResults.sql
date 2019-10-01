SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetServiceProvidersQuickSearchResults') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetServiceProvidersQuickSearchResults
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetServiceProvidersQuickSearchResults] @IdAppUser INT
	,@SearchTerm VARCHAR(30)
	,@ResultCount INT = 5
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(30)
		,@IdWebsite INT
		,@IdAccountHierarchy NVARCHAR(200)
		

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = CASE 
			WHEN Recordtype = 2
				THEN IdRecord
			ELSE NULL
			END
		,@IdAccountHierarchy=IdAccountHierarchy
	FROM AppUser WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT TOP (@ResultCount) sp.Company AS Title
		, spc.Description AS Subtitle
		,sp.IdServiceProvider AS Id
	FROM ServiceProvider sp WITH (NOLOCK)
	INNER JOIN ServiceProviderCategory spc  WITH (NOLOCK) ON sp.IdServiceProviderCategory = spc.IdServiceProviderCategory
	WHERE IdAccountGroup = @IdAccountGroup
		AND (
			IdAccount = @IdAccount
			OR @IdAccount = 0
			OR sp.IdAccountHierarchy LIKE @IdAccountHierarchy+'%'
			)
		AND Active = 'Y'
		AND (
			Company LIKE '%' + @SearchTerm + '%'
			OR spc.Description LIKE '%' + @SearchTerm + '%'
			)
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetServiceProvidersQuickSearchResults
	TO [crm]