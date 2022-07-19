SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AgentWebsiteMediaCarousel_GetDisplayOption') IS NOT NULL
	DROP PROCEDURE usp_CRM_AgentWebsiteMediaCarousel_GetDisplayOption
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_GetDisplayOption] @IdAppUser INT
AS
BEGIN
	SELECT ActiveMedia
		,Listing
		,Neighborhood
		,[Custom]
	FROM [AgentWebsiteMediaCarousel_DisplayOption]
	WHERE IdAppuser = @IdAppUser
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteMediaCarousel_GetDisplayOption]
	TO [crm]