SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE dbo.[usp_Refresh_SaveManualEnterlistingsWithSoldType_InactiveStatus]
AS
BEGIN

	;WITH CTE
	AS (
		SELECT DISTINCT a.IdListing
			,c.IdPropertyWebsite
			,b.SubscriptionId
			,c.IdRequest
			,ROW_NUMBER() OVER (
				PARTITION BY c.IdListing ORDER BY c.IdRequest DESC
				) AS OrderNo
		FROM EnterListings_ManuallyEntered a WITH (NOLOCK)
		INNER JOIN PropertyWebsite_PaidSubscription b WITH (NOLOCK) ON a.IdListing = b.IdListing
		INNER JOIN PropertyWebsiteRequest c WITH (NOLOCK) ON a.IdListing = c.IdListing
		WHERE (
				a.IdListingStatus = 2
				OR a.IdListingType = 3
				)
		)
		,CTE1
	AS (
		SELECT *
		FROM CTE
		WHERE OrderNo = 1
		)
	INSERT INTO PropertyWebsite_CancelSubscription (
		IdPropertyWebsite
		,IdListing
		,SubscriptionId
		,IdRequest
		,DateCreated
		,ProcessStatus
		,RetryStatus
		,IsCanceled
		,IsFeed
		)
	SELECT a.IdPropertyWebsite
		,a.IdListing
		,a.SubscriptionId
		,a.IdRequest
		,GETDATE()
		,0
		,0
		,0
		,0
	FROM CTE1 a
	LEFT JOIN PropertyWebsite_CancelSubscription b ON a.SubscriptionId = b.SubscriptionId
	WHERE b.SubscriptionId IS NULL
END
GO

GRANT EXEC
	ON [dbo].usp_Refresh_SaveManualEnterlistingsWithSoldType_InactiveStatus
	TO [crm]