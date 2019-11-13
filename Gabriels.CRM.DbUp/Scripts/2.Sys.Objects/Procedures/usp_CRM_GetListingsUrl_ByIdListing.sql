SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetListingsUrl_ByIdListing') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetListingsUrl_ByIdListing
GO

CREATE procedure  [dbo].[usp_CRM_GetListingsUrl_ByIdListing] 
@IdListings NVarCharTVP READONLY

As
Begin

Select CASE WHEN [Value] LIKE '526-l%' THEN 'www.elliman.com/{{IdMLS}}' 
			ELSE dbo.udf_CRM_GetListingUrl_IdListing([Value],'url') END as SeoURL,
		ISNULL(dbo.udf_CRM_GetListingUrl_IdListing([Value],'idlisting'),[Value]) as IdListing,
		[value] as CRMIdListing
From @IdListings

END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetListingsUrl_ByIdListing
	TO [crm]
