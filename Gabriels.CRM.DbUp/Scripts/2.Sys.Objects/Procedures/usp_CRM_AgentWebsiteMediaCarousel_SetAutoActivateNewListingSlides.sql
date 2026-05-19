
		SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SetAutoActivateNewListingSlides] @IdAppUser INT
	,@AutoActivate BIT = 0
AS
BEGIN

	IF EXISTS (
			SELECT TOP 1 1
			FROM AgentWebsiteMediaCarousel_DisplayOption
			WHERE IdAppUser = @IdAppUser
			)
	BEGIN
		UPDATE AgentWebsiteMediaCarousel_DisplayOption
		SET AutoActivate = @AutoActivate
		WHERE IdAppUser = @IdAppUser
	END
	ELSE
	BEGIN
		INSERT INTO AgentWebsiteMediaCarousel_DisplayOption (
		IdAppUser
		,ActiveMedia
		,Listing
		,Neighborhood
		,Custom
		,AutoActivate
		,AutoUpdateListings
		,UseMediaInRandomOrder
			)
		SELECT @IdAppUser
		,ActiveMedia
		,Listing
		,Neighborhood
		,Custom
		,@AutoActivate
		,AutoUpdateListings
		,UseMediaInRandomOrder
		FROM AgentWebsiteMediaCarousel_DisplayOption
		WHERE IdAppUser = 0
	END
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_AgentWebsiteMediaCarousel_SetAutoActivateNewListingSlides
	TO [crm]


