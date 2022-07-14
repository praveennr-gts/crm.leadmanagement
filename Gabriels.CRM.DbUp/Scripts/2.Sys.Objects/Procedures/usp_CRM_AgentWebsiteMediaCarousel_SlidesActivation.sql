SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AgentWebsiteMediaCarousel_SlidesActivation') IS NOT NULL
	DROP PROCEDURE usp_CRM_AgentWebsiteMediaCarousel_SlidesActivation
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SlidesActivation] @IdAppUser INT
	,@Activate BIT = NULL
	,@IdSlide INT = NULL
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
				WHEN (@Listings = 1)
					THEN 'Y'
				ELSE 'N'
				END
		WHERE IdAppUser = @IdAppUser
			AND [Type] = 'listing'
			AND @Listings = 1

		UPDATE AgentWebsiteMediaCarousel_Slides
		SET Active = CASE 
				WHEN (@Neighborhoods = 1)
					THEN 'Y'
				ELSE 'N'
				END
		WHERE IdAppUser = @IdAppUser
			AND [Type] = 'neighborhood'
			AND @Neighborhoods = 1

		UPDATE AgentWebsiteMediaCarousel_Slides
		SET Active = CASE 
				WHEN (@Custom = 1)
					THEN 'Y'
				ELSE 'N'
				END
		WHERE IdAppUser = @IdAppUser
			AND [Type] = 'custom'
			AND @Custom = 1
	END
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SlidesActivation]
	TO [crm]
GO

