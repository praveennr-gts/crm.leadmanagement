SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetCustomNeighborhoods') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetCustomNeighborhoods
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetCustomNeighborhoods] @IdWebsite INT
AS
BEGIN
	SELECT 
		Name AS RegionName
		,RegionId AS IdRegion
	FROM dbo.Cache_CustomNeighborhoods
	WHERE IdWebsite = @IdWebsite
	ORDER BY Name
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetCustomNeighborhoods
	TO [crm]