SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetExpiredListingsDetailsQuickSearchResults') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetExpiredListingsDetailsQuickSearchResults
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetExpiredListingsDetailsQuickSearchResults] @IdAppUser INT
	,@SearchTerm VARCHAR(30)
	,@ResultCount INT = 5
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(30)
		,@IdWebsite INT
		,@SQL NVARCHAR(MAX)

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = CASE 
			WHEN Recordtype = 2
				THEN IdRecord
			ELSE NULL
			END
	FROM AppUser WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT TOP (@ResultCount) ISNULL(a.addrdisplay, '') AS Title
		,'' AS Subtitle
		,a.IdRecord_Web AS Id
	FROM [ext].[vw_PersistentRecords_Endeca_Listings_History] a WITH (NOLOCK)
	WHERE a.IdWebsite = @IdWebsite
		AND (
			a.addrdisplay LIKE '%' + @SearchTerm + '%'
			OR a.IdMLS LIKE '%' + @SearchTerm + '%'
			)
END
GO
GRANT EXEC
	ON [dbo].usp_CRM_GetExpiredListingsDetailsQuickSearchResults
	TO [crm]