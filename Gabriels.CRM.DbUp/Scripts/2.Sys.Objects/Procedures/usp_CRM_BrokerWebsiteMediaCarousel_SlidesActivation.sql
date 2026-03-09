SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsiteMediaCarousel_SlidesActivation]
	@IdAppUser INT,
	@Activate BIT,
	@IdSlide BIGINT = NULL,
	@All BIT = NULL,
	@Listings BIT = NULL,
	@Neighborhoods BIT = NULL,
	@Custom BIT = NULL
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite 
	FROM Cache_ParentAccounts a
	INNER JOIN vw_AppUser_AppUserContexts b
		ON a.IdAccountGroup = b.IdAccountGroup 
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUser = @IdAppUser

	-- CASE 1: Specific slide update
	IF (ISNULL(@IdSlide, '') <> '')
	BEGIN

		UPDATE BrokerWebsiteMediaCarousel_Slides
		SET Active = CASE WHEN (@Activate = 1) THEN 'Y' ELSE 'N' END
		WHERE IdWebsite = @IdWebsite
		  AND IdSlide = @IdSlide

		-- NEW LOGIC: If deactivating a single slide and it’s of type 'listing', delete it
		IF (@Activate = 0)
		BEGIN

			INSERT INTO [BrokerWebsiteMediaCarousel_Slides_Archive]
				(IdSlide,IdListing,Title,Type,ImageURL,ClickThroughLink,VideoUrl,IdWebsite,Active,OrderNo,Location,DateArchived)
			SELECT IdSlide,IdListing,Title,Type,ImageURL,ClickThroughLink,VideoUrl,IdWebsite,Active,OrderNo,Location,GETDATE()
				FROM BrokerWebsiteMediaCarousel_Slides
				WHERE IdWebsite = @IdWebsite
					AND IdSlide = @IdSlide
					AND [Type] = 'listing'

			DELETE FROM BrokerWebsiteMediaCarousel_Slides
			WHERE IdWebsite = @IdWebsite
			  AND IdSlide = @IdSlide
			  AND [Type] = 'listing'
		END
	END

	-- CASE 2: All slides update
	ELSE IF (ISNULL(@All, '') <> '')
	BEGIN
		UPDATE BrokerWebsiteMediaCarousel_Slides
		SET Active = CASE WHEN (@Activate = 1) THEN 'Y' ELSE 'N' END
		WHERE IdWebsite = @IdWebsite

		-- NEW LOGIC: If deactivating all slides, delete all listing-type slides
		IF (@Activate = 0)
		BEGIN

		INSERT INTO [BrokerWebsiteMediaCarousel_Slides_Archive]
			(IdSlide,IdListing,Title,Type,ImageURL,ClickThroughLink,VideoUrl,IdWebsite,Active,OrderNo,Location,DateArchived)
		SELECT IdSlide,IdListing,Title,Type,ImageURL,ClickThroughLink,VideoUrl,IdWebsite,Active,OrderNo,Location,GETDATE()
			FROM BrokerWebsiteMediaCarousel_Slides
			WHERE IdWebsite = @IdWebsite
			  AND [Type] = 'listing'

			DELETE FROM BrokerWebsiteMediaCarousel_Slides
			WHERE IdWebsite = @IdWebsite
			  AND [Type] = 'listing'
		END
	END

	-- CASE 3: Selective updates (Listings / Neighborhoods / Custom)
	ELSE
	BEGIN
		-- Listings
		UPDATE BrokerWebsiteMediaCarousel_Slides
		SET Active = CASE WHEN (@Activate = 1) THEN 'Y' ELSE 'N' END
		WHERE IdWebsite = @IdWebsite
		  AND [Type] = 'listing'
		  AND ISNULL(@Listings, 0) = 1

		-- NEW LOGIC: If deactivating listing slides, delete them
		IF (@Activate = 0 AND ISNULL(@Listings, 0) = 1)
		BEGIN

		INSERT INTO [BrokerWebsiteMediaCarousel_Slides_Archive]
			(IdSlide,IdListing,Title,Type,ImageURL,ClickThroughLink,VideoUrl,IdWebsite,Active,OrderNo,Location,DateArchived)
		SELECT IdSlide,IdListing,Title,Type,ImageURL,ClickThroughLink,VideoUrl,IdWebsite,Active,OrderNo,Location,GETDATE()
			FROM BrokerWebsiteMediaCarousel_Slides
			WHERE IdWebsite = @IdWebsite
			  AND [Type] = 'listing'

			DELETE FROM BrokerWebsiteMediaCarousel_Slides
			WHERE IdWebsite = @IdWebsite
			  AND [Type] = 'listing'
		END

		-- Neighborhoods
		UPDATE BrokerWebsiteMediaCarousel_Slides
		SET Active = CASE WHEN (@Activate = 1) THEN 'Y' ELSE 'N' END
		WHERE IdWebsite = @IdWebsite
		  AND [Type] = 'neighborhood'
		  AND ISNULL(@Neighborhoods, 0) = 1

		-- Custom
		UPDATE BrokerWebsiteMediaCarousel_Slides
		SET Active = CASE WHEN (@Activate = 1) THEN 'Y' ELSE 'N' END
		WHERE IdWebsite = @IdWebsite
		  AND [Type] = 'custom'
		  AND ISNULL(@Custom, 0) = 1
	END

	-- Log change
	INSERT INTO Log_BrokerWebsiteChanges(IdWebsite, ChangeDate, IsChangesPublished)
	SELECT @IdWebsite, GETDATE(), 0
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsiteMediaCarousel_SlidesActivation
	TO [crm]
