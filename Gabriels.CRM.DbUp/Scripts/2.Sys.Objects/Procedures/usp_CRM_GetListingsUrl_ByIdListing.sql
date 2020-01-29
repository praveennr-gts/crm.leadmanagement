SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetListingsUrl_ByIdListing') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetListingsUrl_ByIdListing
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetListingsUrl_ByIdListing] @IdListings NVarCharTVP READONLY
AS
BEGIN
	SELECT dbo.udf_CRM_GetListingUrl_IdListing_DE([Value], 'url') AS SeoURL
		,ISNULL(dbo.udf_CRM_GetListingUrl_IdListing_DE([Value], 'idlisting'), [Value]) AS IdListing
		,[value] AS CRMIdListing
	FROM @IdListings
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetListingsUrl_ByIdListing
	TO [crm]