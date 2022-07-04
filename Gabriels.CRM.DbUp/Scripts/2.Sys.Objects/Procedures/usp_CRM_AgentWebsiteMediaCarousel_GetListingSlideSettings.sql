SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AgentWebsiteMediaCarousel_GetListingSlideSettings') IS NOT NULL
	DROP PROCEDURE usp_CRM_AgentWebsiteMediaCarousel_GetListingSlideSettings
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_GetListingSlideSettings] 
	@IdAppUser INT,
	@IdListing NVARCHAR(500)
AS
BEGIN
	SELECT *
	FROM AgentWebsiteMediaCarousel_Slides
	WHERE IdAppuser = @IdAppUser
		AND IdListing = @IdListing
		AND [Type] = 'listing'
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteMediaCarousel_GetListingSlideSettings]
	TO [crm]

