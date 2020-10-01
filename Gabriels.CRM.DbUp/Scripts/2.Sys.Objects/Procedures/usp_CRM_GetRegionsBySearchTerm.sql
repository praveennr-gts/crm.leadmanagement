SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetRegionsBySearchTerm') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetRegionsBySearchTerm
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetRegionsBySearchTerm] @IdWebsite INT
	,@SearchTerm VARCHAR(30) = NULL
	,@ResultCount INT = 20
AS
BEGIN
	SELECT TOP (@ResultCount) IdRegion
		,RegionName AS [RegionName]
	FROM Regions
	WHERE Idwebsite = @IdWebsite
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR RegionName LIKE '%' + @SearchTerm + '%'
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetRegionsBySearchTerm
	TO [crm]