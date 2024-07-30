SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE dbo.[usp_CRM_SaveFeedEnterlistingsWithSoldType_InactiveStatus] @IdPropertyWebsite INT
	,@IdListing NVARCHAR(300)
	,@SubscriptionId NVARCHAR(300)
	,@IdRequest INT
AS
BEGIN
	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM PropertyWebsite_CancelSubscription
			WHERE SubscriptionId = @SubscriptionId
				AND Iscanceled = 1
			)
	BEGIN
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
		SELECT @IdPropertyWebsite
			,@IdListing
			,@SubscriptionId
			,@IdRequest
			,GETDATE()
			,0
			,0
			,0
			,1
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SaveFeedEnterlistingsWithSoldType_InactiveStatus
	TO [crm]