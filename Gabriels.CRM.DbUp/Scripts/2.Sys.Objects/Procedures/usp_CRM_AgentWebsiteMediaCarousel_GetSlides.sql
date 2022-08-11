SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_GetSlides] @IdAppUser INT
	,@Type NVARCHAR(500) = NULL
AS
BEGIN
	IF ISNULL(@Type, '') = ''
	BEGIN
		SELECT [IdSlide]
			,[IdListing]
			,[Title]
			,[Type]
			,[ImageURL]
			,[clickThroughLink]
			,[videoUrl]
			,[IdAppuser]
			,[Active]
			,[OrderNo]
		FROM [AgentWebsiteMediaCarousel_Slides]
		WHERE IdAppuser = @IdAppUser
	END
	ELSE
	BEGIN
		SELECT [IdSlide]
			,[IdListing]
			,[Title]
			,[Type]
			,[ImageURL]
			,[clickThroughLink]
			,[videoUrl]
			,[IdAppuser]
			,[Active]
			,[OrderNo]
		FROM [AgentWebsiteMediaCarousel_Slides]
		WHERE IdAppuser = @IdAppUser
			AND [Type] = ISNULL(@Type,[Type])
	END
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteMediaCarousel_GetSlides]
	TO [crm]
GO

