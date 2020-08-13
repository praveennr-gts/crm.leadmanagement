SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetPropertyWebsiteDedicatedDomainInformation') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetPropertyWebsiteDedicatedDomainInformation
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetPropertyWebsiteDedicatedDomainInformation] @lastRunTime DATETIME
	,@idwebsite INT
AS
BEGIN
	SELECT DedicatedDomain
		,DateCreated
	FROM Listing_PropertyWebsite
	WHERE IdListing LIKE CAST(@idwebsite AS VARCHAR(50)) + '-%'
		AND ProcessStatus = 1
		AND DateExpired > Getdate()
		AND ISNULL(Dedicateddomain, '') <> ''
		AND (DateCreated > cast(@lastRunTime AS DATETIME) OR RenewedDate > cast(@lastRunTime AS DATETIME))
END
GO
GRANT EXEC
	ON [dbo].usp_Utility_GetPropertyWebsiteDedicatedDomainInformation
	TO [crm]