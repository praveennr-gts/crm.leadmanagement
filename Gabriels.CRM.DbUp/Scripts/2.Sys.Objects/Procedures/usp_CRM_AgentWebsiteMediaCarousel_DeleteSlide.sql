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
	DELETE FROM AgentWebsiteMediaCarousel_Slides
	WHERE IdAppuser = @IdAppUser
		AND IdSlide = @IdSlide

	EXEC [usp_CRM_Sorting_SlidesOrderNo] @IdAppUser = @IdAppUser
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteMediaCarousel_DeleteSlide]
	TO [crm]