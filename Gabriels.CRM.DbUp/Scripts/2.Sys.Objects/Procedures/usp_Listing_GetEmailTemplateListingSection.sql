SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Listing_GetEmailTemplateListingSection]
AS
BEGIN

	SELECT Name, Token, IdListingType
	FROM dbo.EmailTemplate_ListingSection
	
END
GO

GRANT EXEC
	ON [dbo].[usp_Listing_GetEmailTemplateListingSection]
	TO [crm]