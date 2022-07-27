SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SetListingSlideSettings] @IdAppUser INT
	,@IdListing NVARCHAR(500)
	,@Title NVARCHAR(500) = NULL
	,@OrderNo INT = NULL
AS
BEGIN

	IF EXISTS (
			SELECT TOP 1 1
			FROM AgentWebsiteMediaCarousel_Slides
			WHERE IdAppuser = @IdAppUser
				AND IdListing = @IdListing
			)
	BEGIN
		UPDATE AgentWebsiteMediaCarousel_Slides
		SET [Title] = ISNULL(@Title, Title)
			,[OrderNo] = ISNULL(@OrderNo, OrderNo)
		WHERE IdAppuser = @IdAppUser
			AND IdListing = @IdListing
			AND [Type] = 'listing'
			AND Active = 'Y'
	END
	ELSE
	BEGIN
		INSERT INTO AgentWebsiteMediaCarousel_Slides (
			[IdListing]
			,[Title]
			,[Type]
			,[ImageURL]
			,[clickThroughLink]
			,[videoUrl]
			,[IdAppuser]
			,[Active]
			,[OrderNo]
			)
		SELECT @IdListing
			,ISNULL(@Title, '')
			,'listing'
			,''
			,''
			,''
			,@IdAppUser
			,'Y'
			,ISNULL(@OrderNo, '')
	END
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SetListingSlideSettings]
	TO [crm]