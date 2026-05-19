
	SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SetFeedListingIds] @IdAppUser INT
	,@FeedListingIds NVARCHAR(MAX) = NULL
AS
BEGIN
	DECLARE @HasNewListingsBeenAdded BIT = 0

	IF ISNULL(@FeedListingIds, '') <> ''
	BEGIN
		SET @HasNewListingsBeenAdded = 1
	END


	IF EXISTS (
			SELECT TOP 1 1
			FROM AgentWebsiteMediaCarousel_Settings
			WHERE IdAppUser = @IdAppUser
			)
	BEGIN
		UPDATE AgentWebsiteMediaCarousel_Settings
		SET FeedListingIds = @FeedListingIds
			,HasNewListingsBeenAdded = @HasNewListingsBeenAdded
		WHERE IdAppUser = @IdAppUser
	END
	ELSE
	BEGIN
		INSERT INTO AgentWebsiteMediaCarousel_Settings (
			IdAppUser
			,FeedListingIds
			,HasNewListingsBeenAdded
			)
		SELECT @IdAppUser
			,@FeedListingIds
			,@HasNewListingsBeenAdded
	END
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_AgentWebsiteMediaCarousel_SetFeedListingIds
	TO [crm]

