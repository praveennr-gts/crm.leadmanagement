SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetEnterListingBySearchTerm] @IdAppuserContext INT
	,@SearchTerm NVARCHAR(300) = NULL
	,@IdListingStatus INT = NULL
AS
BEGIN
	SELECT DISTINCT a.IdListing
		,a.[Address]
		,ISNULL(NULLIF(a.[AddrDisplay], ''), a.[Address]) AS [AddrDisplay]
		,a.IdMLS
		,b.[Path]
		,ISNULL(a.AddrStateAbbr, '') AS AddrStateAbbr
	INTO #FinalResults
	FROM EnterListings_ManuallyEntered a WITH (NOLOCK)
	LEFT JOIN EnterListings_Multimedia_ManuallyEntered b ON a.IdListing = b.IdListing
		AND b.[Type] = 1
		AND b.[OrderNo] = 1
	WHERE IdAppuserContext = @IdAppuserContext
		AND IsDeleted = 0
		AND (
			ISNULL(@IdListingStatus, '') = ''
			OR (
				ISNULL(@IdListingStatus, '') <> ''
				AND a.IdListingStatus = @IdListingStatus
				)
			)
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR ISNULL(a.[Address], '') LIKE '%' + @SearchTerm + '%'
			OR ISNULL(a.[AddrDisplay], '') LIKE '%' + @SearchTerm + '%'
			OR ISNULL(a.[IdListing], '') LIKE '%' + @SearchTerm + '%'
			OR ISNULL(a.IdMLS, '') LIKE '%' + @SearchTerm + '%'
			)

	SELECT *
	FROM #FinalResults
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetEnterListingBySearchTerm
	TO [crm]