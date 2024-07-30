SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE dbo.[usp_CRM_GetFeedlistingsWithPaidSubscriptions]
AS
BEGIN
	SELECT TOP 5 IdListing
		,SubscriptionId
		,IdPropertyWebsite
		,IdRequest
	INTO #Process_FeedListings
	FROM PropertyWebsite_FeedListings
	WHERE [FeedSent] = 0

	UPDATE PropertyWebsite_FeedListings
	SET [FeedSent] = 1
	FROM PropertyWebsite_FeedListings a
	INNER JOIN #Process_FeedListings b ON a.IdListing = b.IdListing
		AND a.SubscriptionId = b.SubscriptionId

	SELECT IdListing
		,SubscriptionId
		,IdPropertyWebsite
		,IdRequest
	FROM #Process_FeedListings
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetFeedlistingsWithPaidSubscriptions
	TO [crm]