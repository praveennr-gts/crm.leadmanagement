SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Refresh_GetFeedPropertyWebsiteListingsWithPaidSubscription]
AS
BEGIN
	DECLARE @MinId INT
		,@MaxId INT
		,@IdListing NVARCHAR(300)
		,@SubscriptionId NVARCHAR(300)
		,@IdWebsite INT
		,@TodayDate DATETIME
		,@Next7Days DATETIME;
		
	TRUNCATE TABLE PropertyWebsite_FeedListings		

	;WITH CTE
	AS (
		SELECT DISTINCT a.IdListing
			,a.SubscriptionId
		FROM PropertyWebsite_PaidSubscription a WITH (NOLOCK)
		LEFT JOIN EnterListings_ManuallyEntered b WITH (NOLOCK) ON a.IdListing = b.IdListing
		WHERE b.IdListing IS NULL
		)
		,CTE1
	AS (
		SELECT DISTINCT a.*
			,b.IdPropertyWebsite
			,b.IdRequest
			,ROW_NUMBER() OVER (
				PARTITION BY b.IdListing ORDER BY b.IdRequest DESC
				) AS OrderNo
		FROM CTE a
		LEFT JOIN PropertyWebsiteRequest b WITH (NOLOCK) ON a.IdListing = b.IdListing
		)
		,CTE2
	AS (
		SELECT *
		FROM CTE1
		WHERE OrderNo = 1
		)
	INSERT INTO PropertyWebsite_FeedListings (
		IdListing
		,SubscriptionId
		,IdPropertyWebsite
		,IdRequest
		,FeedSent
		)
	SELECT DISTINCT IdListing
		,SubscriptionId
		,IdPropertyWebsite
		,IdRequest
		,0
	FROM CTE2
END
GO

GRANT EXEC
	ON [dbo].usp_Refresh_GetFeedPropertyWebsiteListingsWithPaidSubscription
	TO [crm]