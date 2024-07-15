SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetManualActiveEnterlistingsByIdAppuserContext] @IdAppuserContext INT
	,@SearchTerm NVARCHAR(300) = NULL
AS
BEGIN
		;

	WITH CTE
	AS (
		SELECT IdListing
			,[Address] + ', ' + [AddrCity] + ', ' + [AddrState] + ', ' + [Addrcountry] + ', ' + [AddrZip] AS [Address]
			,[AddrDisplay]
			,1 AS [ListingType]
		FROM EnterListings_ManuallyEntered WITH (NOLOCK)
		WHERE IdAppuserContext = @IdAppuserContext
			AND IsDeleted = 0
			AND IdListingStatus IN (
				1
				,4
				)
			AND (
				ISNULL(@SearchTerm, '') = ''
				OR ISNULL([Address], '') LIKE '%' + @SearchTerm + '%'
				OR ISNULL([AddrCity], '') LIKE '%' + @SearchTerm + '%'
				OR ISNULL([AddrState], '') LIKE '%' + @SearchTerm + '%'
				OR ISNULL([Addrcountry], '') LIKE '%' + @SearchTerm + '%'
				OR ISNULL([AddrZip], '') LIKE '%' + @SearchTerm + '%'
				)
		)
	SELECT *
	INTO #temp
	FROM CTE

	SELECT DISTINCT a.*
		,CASE 
			WHEN (b.IdPropertyWebsite IS NOT NULL)
				THEN 1
			ELSE 0
			END AS [IsPropertyWebsiteAvailable]
	FROM #temp A
	LEFT JOIN Listing_PropertyWebsite b WITH (NOLOCK) ON a.IdListing = REPLACE(b.IdListing, '-offline', '')
		AND b.ProcessStatus = 1
		AND b.DateExpired > GETDATE()
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetManualActiveEnterlistingsByIdAppuserContext
	TO [crm]