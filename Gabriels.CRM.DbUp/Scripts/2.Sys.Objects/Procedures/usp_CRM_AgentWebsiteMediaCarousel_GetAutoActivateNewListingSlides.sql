SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_GetAutoActivateNewListingSlides] @IdAppUser INT
AS
BEGIN

	SELECT AutoActivate
	FROM AgentWebsiteMediaCarousel_DisplayOption
	WHERE IdAppUser = @IdAppUser
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_AgentWebsiteMediaCarousel_GetAutoActivateNewListingSlides
	TO [crm]
