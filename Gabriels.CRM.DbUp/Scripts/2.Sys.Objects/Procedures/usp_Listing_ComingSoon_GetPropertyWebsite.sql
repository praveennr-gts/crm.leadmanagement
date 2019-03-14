SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Listing_ComingSoon_GetPropertyWebsite') IS NOT NULL
	DROP PROCEDURE usp_Listing_ComingSoon_GetPropertyWebsite
GO

CREATE PROCEDURE usp_Listing_ComingSoon_GetPropertyWebsite @IdPocketListing INT
AS
BEGIN
	SELECT b.IdRequest
		,b.DateCreated
		,b.ProcessStatus
		,b.IdPocketListing
		,a.IdComingSoonPropertyWebsite
		,a.IdPropertyWebsite
		,a.WebsiteUrl
		,b.DomainName AS 'DedicatedDomain'
		,b.BackgroundImageUrl
		,b.PropertyNameHeadline
		,b.PropertySubHeadline
		,b.PropertyDescriptionMinimal
		,b.AgentEmail
		,b.AutoresponderMessage
		,b.DateTimeToCountdown
		,b.Timezone
	FROM Listing_PropertyWebsite_ComingSoon a
	INNER JOIN (
		SELECT TOP 1 *
		FROM PropertyWebsiteRequest_ComingSoon
		WHERE IdPocketListing = @IdPocketListing
		ORDER BY IdRequest DESC
		) b ON a.IdPocketListing = b.IdPocketListing
END
GO

GRANT EXEC
	ON [dbo].usp_Listing_ComingSoon_GetPropertyWebsite
	TO [crm]