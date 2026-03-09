SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SetSlideSettings] @IdAppUser INT
	,@IdSlide BIGINT = NULL
	,@IdListing NVARCHAR(500) = NULL
	,@Title NVARCHAR(500) = NULL
	,@Active NVARCHAR(500) = NULL
	,@ClickThroughLink NVARCHAR(500) = NULL
	,@ImageURL NVARCHAR(500) = NULL
	,@VideoUrl NVARCHAR(500) = NULL
	,@Type NVARCHAR(500) = NULL
	,@OrderNo INT = NULL
	,@Location NVARCHAR(500) = NULL
AS
BEGIN

	IF EXISTS (
			SELECT TOP 1 1
			FROM AgentWebsiteMediaCarousel_Slides
			WHERE IdAppuser = @IdAppUser
				AND IdSlide = @IdSlide AND @IdSlide > 0
			)
	BEGIN
		UPDATE AgentWebsiteMediaCarousel_Slides
		SET [IdListing] = ISNULL(@IdListing, IdListing)
			,[Title] = ISNULL(@Title, Title)
			,[Active] = ISNULL(@Active, Active)
			,[ClickThroughLink] = CASE WHEN @Type='custom' AND @ClickThroughLink NOT LIKE 'http%' THEN 'http://'+@ClickThroughLink ELSE @ClickThroughLink END
			,[ImageURL] = ISNULL(@ImageURL, ImageURL)
			,[VideoUrl] = ISNULL(@VideoUrl, VideoUrl)
			,[Type] = ISNULL(@Type, [Type])
			,[OrderNo] = ISNULL(@OrderNo, OrderNo)
			,[Location] = ISNULL(@Location, Location)
		WHERE IdAppuser = @IdAppUser
			AND IdSlide = @IdSlide

			INSERT INTO Log_AgentWebsiteChanges(IdAppUser,ChangeDate,IsChangesPublished)
	SELECT @IdAppUser,GETDATE(),0
	END
	ELSE
	BEGIN
		INSERT INTO AgentWebsiteMediaCarousel_Slides (
			[IdAppUser]
			,[IdListing]
			,[Title]
			,[Active]
			,[ClickThroughLink]
			,[ImageURL]
			,[VideoUrl]
			,[Type]
			,[OrderNo]
			,[Location]
			)
		SELECT @IdAppUser
			,ISNULL(@IdListing, '')
			,ISNULL(@Title, '')
			,ISNULL(@Active, '')
			,CASE WHEN @Type='custom' AND @ClickThroughLink NOT LIKE 'http%' AND ISNULL(@ClickThroughLink, '')<>'' THEN 'http://'+@ClickThroughLink ELSE @ClickThroughLink END
			,ISNULL(@ImageURL, '')
			,ISNULL(@VideoUrl, '')
			,ISNULL(@Type, '')
			,ISNULL(@OrderNo, '')
			,ISNULL(@Location,'')

			SET @IdSlide = Scope_Identity() 

			INSERT INTO Log_AgentWebsiteChanges(IdAppUser,ChangeDate,IsChangesPublished)
	SELECT @IdAppUser,GETDATE(),0
	END

	EXEC [usp_CRM_Sorting_SlidesOrderNo] @IdAppUser = @IdAppUser

	SELECT @IdSlide AS IdSlide
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AgentWebsiteMediaCarousel_SetSlideSettings
	TO [crm]