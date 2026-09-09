-- =====================================================================
-- Media Carousel sync - changes to EXISTING database objects
--
-- Two things happen here:
--   1. SlideOrigin is added to the slide tables, the TVP and the procs that
--      read and write them.
--   2. Location is added to the GetSlides select lists - see the warning below.
-- =====================================================================


-- ---------------------------------------------------------------------
-- 1. SlideOrigin column
-- ---------------------------------------------------------------------

IF COL_LENGTH('AgentWebsiteMediaCarousel_Slides', 'SlideOrigin') IS NULL
BEGIN
	ALTER TABLE AgentWebsiteMediaCarousel_Slides ADD SlideOrigin VARCHAR(40) NULL;
END
GO

IF COL_LENGTH('BrokerWebsiteMediaCarousel_Slides', 'SlideOrigin') IS NULL
BEGIN
	ALTER TABLE BrokerWebsiteMediaCarousel_Slides ADD SlideOrigin VARCHAR(40) NULL;
END
GO

-- Backfill runs separately - see 001b_BackfillSlideOrigin.sql. It is batched and
-- reports before/after counts, which matters on tables this size. Run it before
-- enabling the service.


-- ---------------------------------------------------------------------
-- 2. SlideTVP - add SlideOrigin
--
-- ⚠️ A table type cannot be altered. It has to be dropped and recreated, and
--    every procedure that references it must be dropped first. Below is the
--    shape the type needs; run it during a deployment window and recreate the
--    dependent procedures (SaveSlides, and anything else using SlideTVP)
--    immediately afterwards.
--
--    Confirm the existing column definitions before running - the types below
--    are inferred from SlideInfo and the SaveSlides procs, not read from the
--    live type definition.
-- ---------------------------------------------------------------------

/*
DROP PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SaveSlides];
DROP PROCEDURE [dbo].[usp_CRM_BrokerWebsiteMediaCarousel_SaveSlides];
-- plus any other procedure taking a SlideTVP parameter
GO

DROP TYPE dbo.SlideTVP;
GO

CREATE TYPE dbo.SlideTVP AS TABLE
(
	IdSlide          INT            NULL,
	IdListing        VARCHAR(50)    NULL,
	Title            NVARCHAR(500)  NULL,
	clickThroughLink NVARCHAR(1000) NULL,
	ImageURL         NVARCHAR(1000) NULL,
	videoUrl         NVARCHAR(1000) NULL,
	Active           VARCHAR(1)     NULL,
	[Type]           VARCHAR(50)    NULL,
	OrderNo          INT            NULL,
	[Location]       NVARCHAR(500)  NULL,
	SlideOrigin      VARCHAR(40)    NULL     -- NEW, last, matching TVPColumnDefinition.Slide
);
GO
*/


-- ---------------------------------------------------------------------
-- 3. SaveSlides - carry SlideOrigin through both branches
--
-- Apply to BOTH usp_CRM_AgentWebsiteMediaCarousel_SaveSlides and
-- usp_CRM_BrokerWebsiteMediaCarousel_SaveSlides.
--
-- UPDATE branch - add to the SET list:
--       ,[SlideOrigin] = b.[SlideOrigin]
--
-- INSERT branch - add to the column list and the SELECT list:
--       ,[SlideOrigin]
--       ,ISNULL([SlideOrigin], 'AgentSelected')
--
-- ⚠️ Behaviour worth knowing about rather than changing: SaveSlides branches on
--    whether ANY row in the TVP carries an IdSlide. A batch mixing new and
--    existing slides silently drops the new ones. The sync always sends one or
--    the other, never both.
-- ---------------------------------------------------------------------


-- ---------------------------------------------------------------------
-- 4. GetSlides - return Location and SlideOrigin
--
-- ⚠️ Location is missing from the current select lists while SlideInfo has the
--    property, so it hydrates as NULL. Any read-modify-write through SaveSlides
--    then writes it back as '' and the value is gone. ReorderSlidesAsync does
--    exactly that today, so reordering a carousel containing video/location
--    slides already blanks their Location.
--
-- Add to EVERY select list in:
--   usp_CRM_AgentWebsiteMediaCarousel_GetSlides   (both branches)
--   usp_CRM_BrokerWebsiteMediaCarousel_GetSlides  (both branches)
--
--       ,[Location]
--       ,[SlideOrigin]
-- ---------------------------------------------------------------------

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
			,[Location]
			,[SlideOrigin]
		FROM [AgentWebsiteMediaCarousel_Slides]
		WHERE IdAppuser = @IdAppUser
		ORDER BY [OrderNo]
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
			,[Location]
			,[SlideOrigin]
		FROM [AgentWebsiteMediaCarousel_Slides]
		WHERE IdAppuser = @IdAppUser
			AND [Type] = ISNULL(@Type, [Type])
		ORDER BY [OrderNo]
	END
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteMediaCarousel_GetSlides]
	TO [crm]
GO

-- Broker variant: same two additions. Not scripted here because the current
-- definition wasn't available - apply the same [Location] and [SlideOrigin]
-- columns to both branches of usp_CRM_BrokerWebsiteMediaCarousel_GetSlides.
