SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetListingsBackfillProviderClientIds') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetListingsBackfillProviderClientIds
GO

CREATE PROCEDURE usp_CRM_GetListingsBackfillProviderClientIds @IdWebsite INT
AS
BEGIN
	SELECT F.[Value] IdClients
	FROM [ext].[vw_CMS_CustomSiteVariables] M
	CROSS APPLY dbo.fn_split(M.[Value], ',') F
	WHERE IdWebsite = @IdWebsite
		AND Name = 'ListingsBackfillProviderClientIds'
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetListingsBackfillProviderClientIds
	TO [crm]