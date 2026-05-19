
	SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SetMediaCarouselListingsAdded] @IdAppUser INT
	,@MediaCarouselListingsAdded BIT = 0
AS
BEGIN


	IF EXISTS (
			SELECT TOP 1 1
			FROM AgentWebsiteMediaCarousel_Settings
			WHERE IdAppUser = @IdAppUser
			)
	BEGIN
		UPDATE AgentWebsiteMediaCarousel_Settings
		SET MediaCarouselListingsAdded = @MediaCarouselListingsAdded
		WHERE IdAppUser = @IdAppUser
	END
	ELSE
	BEGIN
		INSERT INTO AgentWebsiteMediaCarousel_Settings (
			IdAppUser
			,MediaCarouselListingsAdded
			)
		SELECT @IdAppUser
			,@MediaCarouselListingsAdded
	END
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_AgentWebsiteMediaCarousel_SetMediaCarouselListingsAdded
	TO [crm]

