SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Utility_GetExpiredPropertyWebsites] @IdWebsite INT
AS
BEGIN
	SELECT DISTINCT IdPropertyWebsite
		,IdListing
		,ProcessStatus
		,a.WebsiteURL
		,DedicatedDomain
		,Username
		,Password
		,ResponseLog
		,Datecreated
		,DateExpired
		,IdTemplate
		,IncludeBilling
		,InitialDedicatedDomain
		,RenewedDate
		,RedirectURL
		,DateAddedInitialDedicatedDomain
		,PrimaryColor
	FROM Listing_PropertyWebsite a
	INNER JOIN Cache_ParentAccounts b
	on LEFT(IdListing, charindex('-', idlisting) - 1)  = b.ClientIdWebSite
	WHERE b.IdWebsite = @IdWebsite
		AND CONVERT(VARCHAR(10), DateExpired, 121) = DATEADD(day, - 1, CAST(GETDATE() AS DATE))
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetExpiredPropertyWebsites
	TO [crm]