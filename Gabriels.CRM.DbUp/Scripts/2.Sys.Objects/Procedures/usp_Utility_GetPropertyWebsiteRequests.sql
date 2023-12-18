SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Utility_GetPropertyWebsiteRequests]
AS
BEGIN
	SELECT Distinct 
	-- CASE WHEN b.IdAccountGroup=680 THEN 680 ELSE LEFT(a.IdListing, CHARINDEX('-', a.IdListing) - 1) END AS IdWebsite
		a.*
		,b.IdAppUserContext
		,c.WebsiteUrl
	FROM PropertyWebsiteRequest a
	Inner Join AppUser_Contexts b
	On a.IdAppUser=b.IdAppUser
	Inner Join Listing_PropertyWebsite c
	ON a.IdPropertyWebsite = c.IdPropertyWebsite
	Left Join Payments_Logs d
	on a.SubscriptionId=d.SubscriptionId AND d.PaymentStatus='paid'
	WHERE a.ProcessStatus = 0
	AND b.IsDefault = 1
	AND (ISNULL(a.SubscriptionId,'')='' OR d.IdPayment IS NOT NULL)
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetPropertyWebsiteRequests
	TO [crm]
