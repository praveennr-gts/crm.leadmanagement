SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetRSVPQuickSearchResults') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetRSVPQuickSearchResults
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetRSVPQuickSearchResults] @IdAppUser INT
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
		,@IdAccountHierarchy = IdAccountHierarchy
	FROM AppUser
	WHERE IdAppUser = @IdAppUser

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT TOP (@ResultCount) r.NAME AS Title
		,'' AS Subtitle
		,r.IdRSVPEvent AS Id
	FROM RSVPEvent r  WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND (
			IdAccount = @IdAccount
			OR @IdAccount = 0
			OR IdAccountHierarchy LIKE @IdAccountHierarchy+'%'
			)
		AND r.NAME LIKE '%' + @SearchTerm + '%'
		AND Active = 'Y'
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetRSVPQuickSearchResults
	TO [crm]