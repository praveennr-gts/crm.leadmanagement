SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetRegions') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetRegions
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetRegions] @IdWebsite INT = NULL
AS
BEGIN
	SELECT IdRegion
		,RegionName
	FROM Regions
	WHERE Idwebsite = @IdWebsite 
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetRegions
	TO [crm]