SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SetDisplayOption] @IdAppUser INT
	,@ActiveMedia NVARCHAR(50) = NULL
	,@Listing NVARCHAR(50) = NULL
	,@Neighborhood NVARCHAR(50) = NULL
	,@Custom NVARCHAR(50) = NULL 
	,@AutoActivate BIT = 1
	,@AutoUpdateListings BIT = 1
	,@UseMediaInRandomOrder BIT = 0
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM AgentWebsiteMediaCarousel_DisplayOption
			WHERE IdAppuser = @IdAppUser
			)
	BEGIN
		UPDATE AgentWebsiteMediaCarousel_DisplayOption
		SET ActiveMedia = ISNULL(@ActiveMedia, '')
			,Listing = ISNULL(@Listing, '')
			,Neighborhood = ISNULL(@Neighborhood, '')
			,[Custom] = ISNULL(@Custom, '')
			,AutoActivate = ISNULL(@AutoActivate, '')
			,AutoUpdateListings = ISNULL(@AutoUpdateListings, '')
			,UseMediaInRandomOrder = ISNULL(@UseMediaInRandomOrder, '')
		WHERE IdAppuser = @IdAppUser
	END
	ELSE
	BEGIN
		INSERT INTO AgentWebsiteMediaCarousel_DisplayOption (
			IdAppuser
			,ActiveMedia
			,Listing
			,Neighborhood
			,[Custom]
			,AutoActivate
			,AutoUpdateListings
			,UseMediaInRandomOrder
			)
		SELECT @IdAppUser
			,ISNULL(@ActiveMedia, '')
			,ISNULL(@Listing, '')
			,ISNULL(@Neighborhood, '')
			,ISNULL(@Custom, '')
			,ISNULL(@AutoActivate, '')
			,ISNULL(@AutoUpdateListings, '')
			,ISNULL(@UseMediaInRandomOrder, '')
	END
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SetDisplayOption]
	TO [crm]