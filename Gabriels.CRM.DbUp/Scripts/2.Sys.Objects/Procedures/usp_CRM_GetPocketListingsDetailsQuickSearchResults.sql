SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetPocketListingsDetailsQuickSearchResults') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetPocketListingsDetailsQuickSearchResults
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetPocketListingsDetailsQuickSearchResults]
	@IdAppUserContext INT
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
	FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT TOP (@ResultCount) ISNULL(dbo.[udf_CRM_GetExtraInfoKeyValue_AddressPocket](listinginfo, 'addrdisplay'), '') AS Title
		,'' AS Subtitle
		,IdPocketListing AS Id
	FROM Listing_PocketListing WITH (NOLOCK)
	WHERE (
			IdAgent = @IdAgent
			OR @IdAgent IS NULL
			)
		AND IdAccountGroup = @IdAccountGroup
		AND (
			IdAccount = @IdAccount
			OR @IdAccount = 0
			OR AccountHierarchy LIKE @AccountHierarchy + '%'
			)
		AND dbo.[udf_CRM_GetExtraInfoKeyValue_AddressPocket](listinginfo, 'addrdisplay') LIKE '%' + @SearchTerm + '%'
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetPocketListingsDetailsQuickSearchResults
	TO [crm]