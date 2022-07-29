SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SetImageSlideSettings] @IdAppUser INT
	,@IdSlide INT = NULL
	,@Title NVARCHAR(500) = NULL
	,@clickThroughLink NVARCHAR(500) = NULL
	,@ImageURL NVARCHAR(500) = NULL
	,@OrderNo INT = NULL
AS
BEGIN

	DECLARE @MaxOrderNo INT

	SET @MaxOrderNo = (
		SELECT MAX(OrderNo)
		FROM AgentWebsiteMediaCarousel_Slides
		WHERE IdAppuser = @IdAppUser
			AND [Type] = 'custom'
		)

	IF ISNULL(@MaxOrderNo,'') = ''  
	BEGIN
		SET @MaxOrderNo = 0
	END
	
	IF EXISTS (
			SELECT TOP 1 1
			FROM AgentWebsiteMediaCarousel_Slides
			WHERE IdAppuser = @IdAppUser
				AND IdSlide = @IdSlide
				AND [Type] = 'custom'
				AND Active = 'Y'
			)
	BEGIN
		UPDATE AgentWebsiteMediaCarousel_Slides
		SET [Title] = ISNULL(@Title, Title)
			,[clickThroughLink] = ISNULL(@clickThroughLink, clickThroughLink)
			,[ImageURL] = ISNULL(@ImageURL, ImageURL)
			,[OrderNo] = ISNULL(@OrderNo, OrderNo)
		WHERE IdAppuser = @IdAppUser
			AND IdSlide = @IdSlide
			AND [Type] = 'custom'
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
		SELECT ''
			,ISNULL(@Title, '')
			,'custom'
			,''
			,ISNULL(@clickThroughLink, '')
			,''
			,@IdAppUser
			,'Y'
			,@MaxOrderNo + 1
	END
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SetImageSlideSettings]
	TO [crm]