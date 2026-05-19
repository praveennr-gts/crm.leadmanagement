

	SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_GetFeedListingIds] @IdAppUser INT
AS
BEGIN


	SELECT FeedListingIds
	FROM AgentWebsiteMediaCarousel_Settings
	WHERE IdAppUser = @IdAppUser
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_AgentWebsiteMediaCarousel_GetFeedListingIds
	TO [crm]
