
	SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SetHasNewListingsBeenAdded] @IdAppUser INT
	,@HasNewListingsBeenAdded BIT = 0
AS
BEGIN


	IF EXISTS (
			SELECT TOP 1 1
			FROM AgentWebsiteMediaCarousel_Settings
			WHERE IdAppUser = @IdAppUser
			)
	BEGIN
		UPDATE AgentWebsiteMediaCarousel_Settings
		SET HasNewListingsBeenAdded = @HasNewListingsBeenAdded
		WHERE IdAppUser = @IdAppUser
	END
	ELSE
	BEGIN
		INSERT INTO AgentWebsiteMediaCarousel_Settings (
			IdAppUser
			,HasNewListingsBeenAdded
			)
		SELECT @IdAppUser
			,@HasNewListingsBeenAdded
	END
END
GO

GRANT EXEC

	ON [dbo].usp_CRM_AgentWebsiteMediaCarousel_SetHasNewListingsBeenAdded
	TO [crm]
