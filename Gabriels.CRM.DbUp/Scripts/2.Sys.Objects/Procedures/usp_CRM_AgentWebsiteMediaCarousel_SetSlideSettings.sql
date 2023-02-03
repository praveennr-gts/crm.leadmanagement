SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SetSlideSettings] @IdAppUser INT
	,@IdSlide INT = NULL
	,@IdListing NVARCHAR(500) = NULL
	,@Title NVARCHAR(500) = NULL
	,@Active NVARCHAR(500) = NULL
	,@ClickThroughLink NVARCHAR(500) = NULL
	,@ImageURL NVARCHAR(500) = NULL
	,@VideoUrl NVARCHAR(500) = NULL
	,@Type NVARCHAR(500) = NULL
	,@OrderNo INT = NULL
AS
BEGIN

	IF EXISTS (
			SELECT TOP 1 1
			FROM AgentWebsiteMediaCarousel_Slides
			WHERE IdAppuser = @IdAppUser
				AND IdSlide = @IdSlide AND @IdSlide > 0
			)
	BEGIN
		UPDATE AgentWebsiteMediaCarousel_Slides
		SET [IdListing] = ISNULL(@IdListing, IdListing)
			,[Title] = ISNULL(@Title, Title)
			,[Active] = ISNULL(@Active, Active)
			,[ClickThroughLink] = ISNULL(@ClickThroughLink, ClickThroughLink)
			,[ImageURL] = ISNULL(@ImageURL, ImageURL)
			,[VideoUrl] = ISNULL(@VideoUrl, VideoUrl)
			,[Type] = ISNULL(@Type, [Type])
			,[OrderNo] = ISNULL(@OrderNo, OrderNo)
		WHERE IdAppuser = @IdAppUser
			AND IdSlide = @IdSlide
	END
	ELSE
	BEGIN
		INSERT INTO AgentWebsiteMediaCarousel_Slides (
			[IdAppUser]
			,[IdListing]
			,[Title]
			,[Active]
			,[ClickThroughLink]
			,[ImageURL]
			,[VideoUrl]
			,[Type]
			,[OrderNo]
			)
		SELECT @IdAppUser
			,ISNULL(@IdListing, '')
			,ISNULL(@Title, '')
			,ISNULL(@Active, '')
			,ISNULL(@ClickThroughLink, '')
			,ISNULL(@ImageURL, '')
			,ISNULL(@VideoUrl, '')
			,ISNULL(@Type, '')
			,ISNULL(@OrderNo, '')
	END

	EXEC [usp_CRM_Sorting_SlidesOrderNo] @IdAppUser = @IdAppUser
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SetVideoSlideSettings]
	TO [crm]