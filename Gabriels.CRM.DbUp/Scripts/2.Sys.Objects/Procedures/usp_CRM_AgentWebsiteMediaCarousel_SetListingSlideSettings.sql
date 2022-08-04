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
	DECLARE @MaxOrderNo INT
		,@NewOrderNo INT

	SET @MaxOrderNo = (
			SELECT MAX(OrderNo)
			FROM AgentWebsiteMediaCarousel_Slides
			WHERE IdAppuser = @IdAppUser
				AND [Type] = 'listing'
			)

	IF ISNULL(@MaxOrderNo, '') = ''
	BEGIN
		SET @MaxOrderNo = 0
	END

	IF (
			(ISNULL(@OrderNo, '') = '')
			OR EXISTS (
				SELECT TOP 1 1
				FROM AgentWebsiteMediaCarousel_Slides
				WHERE IdAppuser = @IdAppUser
					AND [Type] = 'listing'
					AND OrderNo = @OrderNo
				)
			)
	BEGIN
		SET @NewOrderNo = @MaxOrderNo + 1
	END
	ELSE
	BEGIN
		SET @NewOrderNo = @OrderNo
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM AgentWebsiteMediaCarousel_Slides
			WHERE IdAppuser = @IdAppUser
				AND IdListing = @IdListing
				AND [Type] = 'listing'
				AND Active = 'Y'
			)
	BEGIN
		UPDATE AgentWebsiteMediaCarousel_Slides
		SET [Title] = ISNULL(@Title, Title)
			,[OrderNo] =  ISNULL(@NewOrderNo, OrderNo)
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
			,@NewOrderNo
	END

	EXEC [usp_CRM_Sorting_SlidesOrderNo] @IdAppUser = @IdAppUser
		,@Type = 'listing'
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SetListingSlideSettings]
	TO [crm]