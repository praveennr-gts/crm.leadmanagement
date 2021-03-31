SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_GetPropertyWebsites] @IdWebsite INT
	,@LastRunTime DATETIME = NULL
AS
BEGIN
	DECLARE @LogDate DATETIME

	SET @LogDate = GETDATE()

	INSERT INTO Expired_Listing_PropertyWebsite (
		IdPropertyWebsite
		,IdListing
		,ProcessStatus
		,WebsiteURL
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
		,LogDate
		)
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
		,@LogDate
	FROM Listing_PropertyWebsite a
	INNER JOIN Cache_ParentAccounts b
	on LEFT(IdListing, charindex('-', idlisting) - 1)  = b.ClientIdWebSite
	WHERE b.IdWebsite = @IdWebsite
		AND ProcessStatus = 1
		AND CONVERT(VARCHAR(10), DateExpired, 121) = DATEADD(day, - 1, CAST(GETDATE() AS DATE))
		AND IdListing LIKE '%-%'
		AND NOT EXISTS (SELECT * FROM Expired_Listing_PropertyWebsite WHERE IdPropertyWebsite = a.IdPropertyWebsite)
		

	SELECT DISTINCT a.WebsiteUrl
		,IdListing
		,ISNULL(DedicatedDomain, '') AS DedicatedDomain
		,DateCreated
		,NULLIF(RedirectURL, '') AS RedirectURL
		,ISNULL(IdTemplate, '') AS IdTemplate
		,0 AS IsDeleted
	FROM Listing_PropertyWebsite a
	INNER JOIN Cache_ParentAccounts b
	on LEFT(IdListing, charindex('-', idlisting) - 1)  = b.ClientIdWebSite
	WHERE b.IdWebsite = @IdWebsite
		AND ProcessStatus = 1
		AND DateExpired > Getdate()
		AND (
			@LastRunTime IS NULL
			OR RenewedDate > cast(@LastRunTime AS DATETIME)
			OR DateCreated > cast(@LastRunTime AS DATETIME)
			)
		AND IdListing LIKE '%-%'
	
	UNION
	
	SELECT DISTINCT a.WebsiteUrl
		,IdListing
		,ISNULL(DedicatedDomain, '') AS DedicatedDomain
		,DateCreated
		,NULLIF(RedirectURL, '') AS RedirectURL
		,ISNULL(IdTemplate, '') AS IdTemplate
		,1 AS IsDeleted
	FROM Expired_Listing_PropertyWebsite a
	WHERE LogDate = @LogDate
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetPropertyWebsites
	TO [crm]