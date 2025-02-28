SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsiteMediaCarousel_SetSlideSettings] @IdAppUser INT
	,@IdSlide INT = NULL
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


DECLARE @IdWebsite INT

 Select @IdWebsite = IdWebsite 
 FROM Cache_ParentAccounts a
 Inner Join vw_AppUser_AppUserContexts b
 ON a.IdAccountGroup=b.IdAccountGroup AND a.IdAccount=b.IdAccount
 WHERE b.IdAppUser=@IdAppUser

	IF EXISTS (
			SELECT TOP 1 1
			FROM BrokerWebsiteMediaCarousel_Slides
			WHERE IdWebsite = @IdWebsite
				AND IdSlide = @IdSlide AND @IdSlide > 0
			)
	BEGIN
		UPDATE BrokerWebsiteMediaCarousel_Slides
		SET [IdListing] = ISNULL(@IdListing, IdListing)
			,[Title] = ISNULL(@Title, Title)
			,[Active] = ISNULL(@Active, Active)
			,[ClickThroughLink] = CASE WHEN @Type='custom' AND @ClickThroughLink NOT LIKE 'http%' THEN 'http://'+@ClickThroughLink ELSE @ClickThroughLink END
			,[ImageURL] = ISNULL(@ImageURL, ImageURL)
			,[VideoUrl] = ISNULL(@VideoUrl, VideoUrl)
			,[Type] = ISNULL(@Type, [Type])
			,[OrderNo] = ISNULL(@OrderNo, OrderNo)
			,[Location] = ISNULL(@Location, Location)
		WHERE IdWebsite = @IdWebsite
			AND IdSlide = @IdSlide

			
	INSERT INTO Log_BrokerWebsiteChanges(IdWebsite,ChangeDate,IsChangesPublished)
	SELECT @IdWebsite,GETDATE(),0
	END
	ELSE
	BEGIN
		INSERT INTO BrokerWebsiteMediaCarousel_Slides (
			IdWebsite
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
		SELECT @IdWebsite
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

			
	INSERT INTO Log_BrokerWebsiteChanges(IdWebsite,ChangeDate,IsChangesPublished)
	SELECT @IdWebsite,GETDATE(),0
	END
EXEC [usp_CRM_BrokerWebsiteSorting_SlidesOrderNo] @IdWebsite = @IdWebsite

	SELECT @IdSlide AS IdSlide
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsiteMediaCarousel_SetSlideSettings
	TO [crm]