SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SlidesActivation] @IdAppUser INT
	,@Activate BIT
	,@IdSlide BIGINT = NULL
	,@All BIT = NULL
	,@Listings BIT = NULL
	,@Neighborhoods BIT = NULL
	,@Custom BIT = NULL
AS
BEGIN
	IF (ISNULL(@IdSlide, '') <> '')
	BEGIN
		UPDATE AgentWebsiteMediaCarousel_Slides
		SET Active = CASE 
				WHEN (@Activate = 1)
					THEN 'Y'
				ELSE 'N'
				END
		WHERE IdAppuser = @IdAppUser
			AND IdSlide = @IdSlide
	END
	ELSE IF (ISNULL(@All, '') <> '')
	BEGIN
		UPDATE AgentWebsiteMediaCarousel_Slides
		SET Active = CASE 
				WHEN (@Activate = 1)
					THEN 'Y'
				ELSE 'N'
				END
		WHERE IdAppuser = @IdAppUser
	END
	ELSE
	BEGIN
		UPDATE AgentWebsiteMediaCarousel_Slides
		SET Active = CASE 
				WHEN (@Activate = 1)
					THEN 'Y'
				ELSE 'N'
				END
		WHERE IdAppUser = @IdAppUser
			AND [Type] = 'listing'
			AND ISNULL(@Listings,0) = 1

		UPDATE AgentWebsiteMediaCarousel_Slides
		SET Active = CASE 
				WHEN (@Activate = 1)
					THEN 'Y'
				ELSE 'N'
				END
		WHERE IdAppUser = @IdAppUser
			AND [Type] = 'neighborhood'
			AND ISNULL(@Neighborhoods,0) = 1

		UPDATE AgentWebsiteMediaCarousel_Slides
		SET Active = CASE 
				WHEN (@Activate = 1)
					THEN 'Y'
				ELSE 'N'
				END
		WHERE IdAppUser = @IdAppUser
			AND [Type] = 'custom'
			AND ISNULL(@Custom,0) = 1
	END

	INSERT INTO Log_AgentWebsiteChanges(IdAppUser,ChangeDate,IsChangesPublished)
	SELECT @IdAppUser,GETDATE(),0
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AgentWebsiteMediaCarousel_SlidesActivation
	TO [crm]