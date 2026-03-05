SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_DeleteSlide] 
	@IdAppUser INT,
	@IdSlide BIGINT
AS
BEGIN
	DELETE FROM AgentWebsiteMediaCarousel_Slides
	WHERE IdAppuser = @IdAppUser
		AND IdSlide = @IdSlide

	EXEC [usp_CRM_Sorting_SlidesOrderNo] @IdAppUser = @IdAppUser

	INSERT INTO Log_AgentWebsiteChanges(IdAppUser,ChangeDate,IsChangesPublished)
	SELECT @IdAppUser,GETDATE(),0
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AgentWebsiteMediaCarousel_DeleteSlide
	TO [crm]
