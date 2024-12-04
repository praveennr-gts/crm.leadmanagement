SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Listing_SaveCustomDomainDetails] @DomainName VARCHAR(500)
AS
BEGIN
	DECLARE @SubscriptionId VARCHAR(500) = NULL

	SELECT @SubscriptionId = SubscriptionId
	FROM PropertyWebsiteRequest
	WHERE DomainName = @DomainName

	INSERT INTO Listing_PropertyWebsite_CustomDomainDetails (
		DomainName
		,DatePurchased
		,DateExpired
		,SubscriptionId
		)
	SELECT @DomainName
		,GETDATE()
		,DATEADD(YEAR, 1, GETDATE())
		,@SubscriptionId
END
GO

GRANT EXEC
	ON [dbo].usp_Listing_SaveCustomDomainDetails
	TO [crm]