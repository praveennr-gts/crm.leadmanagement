SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AgentWebsiteMediaCarousel_SetVideoSlideSettings') IS NOT NULL
	DROP PROCEDURE usp_CRM_AgentWebsiteMediaCarousel_SetVideoSlideSettings
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SetVideoSlideSettings] @IdAppUser INT
	,@IdSlide INT = NULL
	,@Title NVARCHAR(500) = NULL
	,@clickThroughLink NVARCHAR(500) = NULL
	,@ImageURL NVARCHAR(500) = NULL
	,@videoUrl NVARCHAR(500) NULL
AS
BEGIN

	IF EXISTS (
			SELECT TOP 1 1
			FROM AgentWebsiteMediaCarousel_Slides
			WHERE IdAppuser = @IdAppUser
				AND IdSlide = @IdSlide
			)
	BEGIN
		UPDATE AgentWebsiteMediaCarousel_Slides
		SET [Title] = ISNULL(@Title, Title)
			,[clickThroughLink] = ISNULL(@clickThroughLink, clickThroughLink)
			,[ImageURL] = ISNULL(@ImageURL, ImageURL)
			,[videoUrl] = ISNULL(@videoUrl, videoUrl)
		WHERE IdAppuser = @IdAppUser
			AND IdSlide = @IdSlide
			AND [Type] = 'custom'
			AND Active = 1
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
		SELECT ''
			,ISNULL(@Title, '')
			,'custom'
			,ISNULL(@ImageURL, '')
			,ISNULL(@clickThroughLink, '')
			,ISNULL(@videoUrl, '')
			,@IdAppUser
			,1
			,''
	END
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SetVideoSlideSettings]
	TO [crm]