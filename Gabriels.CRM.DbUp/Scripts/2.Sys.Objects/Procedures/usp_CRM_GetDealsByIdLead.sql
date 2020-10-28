SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetDealsByIdLead') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetDealsByIdLead
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetDealsByIdLead]
	@IdLead INT
AS
BEGIN
	
	SELECT 
		IdDeal,
		ISNULL(IdListing,'') as IdListing,
		ISNULL(AddressDisplay,'') as AddressDisplay,
		ISNULL(ListingPrice,'') as ListingPrice,
		ClosingDate,
		ContractPrice,
		IdDealStatus
	FROM Deal 
	WHERE IdLead = @IdLead
	AND Active = 'Y'
	ORDER BY DateCreated DESC
	
END	 
GO


GRANT EXEC
	ON [dbo].usp_CRM_GetDealsByIdLead
	TO [crm]