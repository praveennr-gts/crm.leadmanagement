SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AgentWebsiteMediaCarousel_SaveSlides') IS NOT NULL
	DROP PROCEDURE usp_CRM_AgentWebsiteMediaCarousel_SaveSlides
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SaveSlides] @IdAppUser INT
	,@Slides SlideTVP READONLY
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM @Slides
			WHERE ISNULL(IdSlide, '') <> ''
			)
	BEGIN
		UPDATE [AgentWebsiteMediaCarousel_Slides]
		SET [IdListing] = b.[IdListing]
			,[Title] = b.[Title]
			,[clickThroughLink] = b.[clickThroughLink]
			,[ImageURL] = b.[ImageURL]
			,[videoUrl] = b.[videoUrl]
			,[Active] = b.[Active]
			,[Type] = b.[Type]
			,[OrderNo] = b.[OrderNo]
		FROM [AgentWebsiteMediaCarousel_Slides] a WITH (NOLOCK)
		INNER JOIN @Slides b ON a.IdSlide = b.IdSlide
		WHERE IdAppuser = @IdAppUser
			AND ISNULL(b.IdSlide, '') <> ''
	END
	ELSE
	BEGIN
		INSERT INTO [AgentWebsiteMediaCarousel_Slides] (
			[IdListing]
			,[Title]
			,[Type]
			,[ImageURL]
			,[clickThroughLink]
			,[videoUrl]
			,[IdAppuser]
			,[Active]
			,[OrderNo]
			)
		SELECT ISNULL([IdListing], '')
			,ISNULL([Title], '')
			,ISNULL([Type], '')
			,ISNULL([ImageURL], '')
			,ISNULL([clickThroughLink], '')
			,ISNULL([videoUrl], '')
			,ISNULL(@IdAppUser, '')
			,ISNULL([Active], '')
			,ISNULL([OrderNo], '')
		FROM @Slides
		WHERE ISNULL(IdSlide, '') = ''
	END
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SaveSlides]
	TO [crm]
GO

