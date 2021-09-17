SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_GetMkAutomationConfiguration] @IdWebsite INT
AS
BEGIN
	SELECT 'https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/assets/common/ListingMarketingAutomation/website-thumbnail.png' AS WebsitePeviewImageUrl
		,b.Body AS NotificationTemplate
	FROM Configuration_MkListingAutomation_NotificationTemplate a
	INNER JOIN EmailTemplate b ON a.IdTemplate = b.IdEmailTemplate
	WHERE a.IdWebsite = @IdWebsite
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_GetMkAutomationConfiguration
	TO [crm]