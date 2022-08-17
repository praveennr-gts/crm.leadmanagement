SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AgentWebsiteMediaCarousel_DeleteSlide') IS NOT NULL
	DROP PROCEDURE usp_CRM_AgentWebsiteMediaCarousel_DeleteSlide
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_DeleteSlide] 
	@IdAppUser INT,
	@IdSlide INT
AS
BEGIN
	DECLARE @DeletedType NVARCHAR(300)

	SET @DeletedType = (
			SELECT TOP 1 [Type]
			FROM AgentWebsiteMediaCarousel_Slides
			WHERE IdAppuser = @IdAppUser
				AND IdSlide = @IdSlide
			)

	DELETE
	FROM AgentWebsiteMediaCarousel_Slides
	WHERE IdAppuser = @IdAppUser
		AND IdSlide = @IdSlide

	IF NOT ISNULL(@DeletedType, '') = ''
	BEGIN
		EXEC [usp_CRM_Sorting_SlidesOrderNo] @IdAppUser = @IdAppUser, @Type = @DeletedType
	END	
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteMediaCarousel_DeleteSlide]
	TO [crm]