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

	SET @SubscriptionId = (
			SELECT TOP 1 SubscriptionId
			FROM PropertyWebsiteRequest
			WHERE DomainName = @DomainName
			)

	IF EXISTS (
			SELECT TOP 1 1
			FROM Listing_PropertyWebsite_CustomDomainDetails
			WHERE DomainName = @DomainName
			)
	BEGIN
		UPDATE Listing_PropertyWebsite_CustomDomainDetails
		SET DateRenewed = GETDATE()
			,DateExpired = DATEADD(YEAR, 1, GETDATE())
		WHERE DomainName = @DomainName
	END
	ELSE
	BEGIN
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

	UPDATE Listing_PropertyWebsite_CustomDomainRenewal
	SET ProcessStatus = 1
	WHERE DomainName = @DomainName
END
GO

GRANT EXEC
	ON [dbo].usp_Listing_SaveCustomDomainDetails
	TO [crm]