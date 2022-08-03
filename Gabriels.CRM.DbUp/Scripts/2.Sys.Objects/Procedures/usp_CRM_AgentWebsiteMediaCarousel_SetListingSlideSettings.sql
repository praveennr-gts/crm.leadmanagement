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
	
	DECLARE @NewOrderNo INT
		,@CheckExistsOrderNo BIT = 0

	SET @NewOrderNo = (
			SELECT MAX(OrderNo) + 1
			FROM AgentWebsiteMediaCarousel_Slides
			WHERE IdAppuser = @IdAppUser
				AND [Type] = 'custom'
			)

	IF (ISNULL(@OrderNo, '') <> '')
	BEGIN
		IF EXISTS (
				SELECT TOP 1 1
				FROM AgentWebsiteMediaCarousel_Slides
				WHERE IdAppuser = @IdAppUser
					AND [Type] = 'custom'
					AND OrderNo = @OrderNo
				)
		BEGIN
			SET @CheckExistsOrderNo = 1
		END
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
			,[OrderNo] = CASE 
				WHEN ISNULL(@OrderNo, '') = ''
					THEN @NewOrderNo
				WHEN ISNULL(@OrderNo, '') <> ''
					AND @CheckExistsOrderNo = 1
					THEN @NewOrderNo
				WHEN ISNULL(@OrderNo, '') <> ''
					AND @CheckExistsOrderNo = 0
					THEN @OrderNo
				END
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
			,CASE 
				WHEN ISNULL(@OrderNo, '') = ''
					THEN @NewOrderNo
				WHEN ISNULL(@OrderNo, '') <> ''
					AND @CheckExistsOrderNo = 1
					THEN @NewOrderNo
				WHEN ISNULL(@OrderNo, '') <> ''
					AND @CheckExistsOrderNo = 0
					THEN @OrderNo
				END
	END
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SetListingSlideSettings]
	TO [crm]