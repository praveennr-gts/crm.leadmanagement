-- =====================================================================
-- 98 - Rollback reference
--
-- ! NOT RUNNABLE AS-IS. Every statement is commented out on purpose.
--
-- Reverting this deployment is not one script: three of the steps restore
-- procedure definitions that only exist in the environment being deployed to,
-- so they have to be captured BEFORE the deployment starts. This file records
-- what to capture, and what to run for the parts that can be scripted.
--
-- Nothing in the deployment deletes or rewrites existing data. Script 02 is the
-- only one that modifies existing rows, and it only fills a column that was NULL.
-- =====================================================================


-- =====================================================================
-- CAPTURE THIS BEFORE STARTING - it cannot be reconstructed afterwards
-- =====================================================================

/*
-- Save the output of each of these somewhere retrievable. Scripts 05, 06, 07 and
-- 13 replace these definitions, and the only copy of what was there before is
-- whatever is captured now.

EXEC sp_helptext 'usp_CRM_AgentWebsiteMediaCarousel_SaveSlides';
EXEC sp_helptext 'usp_CRM_BrokerWebsiteMediaCarousel_SaveSlides';
EXEC sp_helptext 'usp_CRM_AgentWebsiteMediaCarousel_GetSlides';
EXEC sp_helptext 'usp_CRM_BrokerWebsiteMediaCarousel_GetSlides';
EXEC sp_helptext 'usp_CRM_AgentWebsiteMediaCarousel_GetDisplayOption';
EXEC sp_helptext 'usp_CRM_BrokerWebsiteMediaCarousel_GetDisplayOption';
EXEC sp_helptext 'usp_CRM_AgentWebsiteMediaCarousel_SetDisplayOption';
EXEC sp_helptext 'usp_CRM_BrokerWebsiteMediaCarousel_SetDisplayOption';
EXEC sp_helptext 'usp_GetActiveAgentsAndBrokers';

-- And the table type, which script 04 drops:
SELECT c.column_id, c.name, TYPE_NAME(c.user_type_id) AS DataType, c.max_length, c.is_nullable
FROM sys.table_types tt
INNER JOIN sys.columns c ON c.object_id = tt.type_table_object_id
WHERE tt.name = 'SlideTVP'
ORDER BY c.column_id;
*/


-- =====================================================================
-- ROLLBACK, in reverse order of deployment
-- =====================================================================

-- ---------------------------------------------------------------------
-- Undo 22 - GetSlides without @MarkBrokerWebsiteVisited
--
-- ! Roll the CODE back first. The sync's reads pass @MarkBrokerWebsiteVisited;
--   against the procedure without the parameter every one of those calls fails,
--   and the sync fails for every brokerage.
--
-- The procedure as it stood before 22 is script 06's broker half, verbatim:
-- re-run the second CREATE OR ALTER in script 06 and its GRANT. Nothing else to
-- restore - 22 changes no data, and any IsBrokerWebsiteVisited = 1 written in
-- the meantime was written by the website, as before.
-- ---------------------------------------------------------------------


-- ---------------------------------------------------------------------
-- Undo 13, 07, 06, 05 - restore procedures from the captured definitions.
--
-- ! Restore SaveSlides BEFORE dropping the table type below, and drop the type
--   only once the restored procedures no longer reference the new column.
-- ---------------------------------------------------------------------


-- ---------------------------------------------------------------------
-- Undo 04 - SlideTVP back to ten columns
--
-- Same shape as the deployment: drop the dependent procedures, drop the type,
-- recreate it, recreate the procedures from the captured definitions.
-- ---------------------------------------------------------------------

/*
DROP PROCEDURE dbo.usp_CRM_AgentWebsiteMediaCarousel_SaveSlides;
DROP PROCEDURE dbo.usp_CRM_BrokerWebsiteMediaCarousel_SaveSlides;
GO

DROP TYPE dbo.SlideTVP;
GO

CREATE TYPE [dbo].[SlideTVP] AS TABLE
(
	[IdSlide]          [int]           NULL,
	[IdListing]        [nvarchar](500) NULL,
	[Title]            [nvarchar](500) NULL,
	[ClickThroughLink] [nvarchar](500) NULL,
	[ImageURL]         [nvarchar](500) NULL,
	[VideoUrl]         [nvarchar](500) NULL,
	[Active]           [char](1)       NULL,
	[Type]             [nvarchar](50)  NULL,
	[OrderNo]          [int]           NULL,
	[Location]         [nvarchar](500) NULL
);
GO

-- then recreate both SaveSlides procedures from the captured definitions
*/


-- ---------------------------------------------------------------------
-- Undo 09-12 - the new objects. Nothing outside the sync service reads these,
-- so they can be dropped at any point.
-- ---------------------------------------------------------------------

/*
DROP PROCEDURE IF EXISTS dbo.usp_CRM_MediaCarouselSync_CompleteRun;
DROP PROCEDURE IF EXISTS dbo.usp_CRM_MediaCarouselSync_StartRun;
DROP PROCEDURE IF EXISTS dbo.usp_CRM_MediaCarouselSync_SaveAuditEntries;
DROP PROCEDURE IF EXISTS dbo.usp_CRM_MediaCarouselSync_PurgeSnapshots;
DROP PROCEDURE IF EXISTS dbo.usp_CRM_MediaCarouselSync_SaveSnapshot;
DROP PROCEDURE IF EXISTS dbo.usp_CRM_MediaCarouselSync_GetLatestSnapshot;
DROP PROCEDURE IF EXISTS dbo.usp_CRM_MediaCarouselSync_ResolveIdWebsite;
GO

DROP TYPE IF EXISTS dbo.MediaCarouselSyncAuditTVP;
DROP TYPE IF EXISTS dbo.FeedSnapshotTVP;
GO

DROP TABLE IF EXISTS dbo.MediaCarouselSyncRuns;
DROP TABLE IF EXISTS dbo.MediaCarouselSyncAudit;
DROP TABLE IF EXISTS dbo.MediaCarouselFeedSnapshots;
GO
*/


-- ---------------------------------------------------------------------
-- Undo 08 - indexes
-- ---------------------------------------------------------------------

/*
DROP INDEX IF EXISTS IX_AWMCS_IdAppUser_Type_Active ON AgentWebsiteMediaCarousel_Slides;
DROP INDEX IF EXISTS IX_BWMCS_IdWebsite_Type_Active ON BrokerWebsiteMediaCarousel_Slides;
GO
*/


-- ---------------------------------------------------------------------
-- Undo 03 - ListingSource
--
-- The default constraint has to go first or the column will not drop.
-- ---------------------------------------------------------------------

/*
ALTER TABLE AgentWebsiteMediaCarousel_DisplayOption DROP CONSTRAINT DF_AWMCDO_ListingSource;
ALTER TABLE AgentWebsiteMediaCarousel_DisplayOption DROP COLUMN ListingSource;
GO

ALTER TABLE BrokerWebsiteMediaCarousel_DisplayOption DROP CONSTRAINT DF_BWMCDO_ListingSource;
ALTER TABLE BrokerWebsiteMediaCarousel_DisplayOption DROP COLUMN ListingSource;
GO
*/


-- ---------------------------------------------------------------------
-- Undo 02 - the backfill
--
-- ! Only valid BEFORE the first sync run. Afterwards a slide the service marked
--   AutoActivated and one the backfill marked AgentSelected are just values in a
--   column, with nothing recording which wrote them - so a blanket reset would
--   erase real data.
--
--   If the service has already run, skip this and leave the column populated.
--   Undoing 01 below removes it entirely anyway.
-- ---------------------------------------------------------------------

/*
UPDATE AgentWebsiteMediaCarousel_Slides SET SlideOrigin = NULL WHERE SlideOrigin = 'AgentSelected';
UPDATE BrokerWebsiteMediaCarousel_Slides SET SlideOrigin = NULL WHERE SlideOrigin = 'AgentSelected';
GO
*/


-- ---------------------------------------------------------------------
-- Undo 01 - SlideOrigin
--
-- Run only after 04/05 have been reverted: the restored SaveSlides procedures
-- must no longer reference the column.
-- ---------------------------------------------------------------------

/*
ALTER TABLE AgentWebsiteMediaCarousel_Slides DROP COLUMN SlideOrigin;
ALTER TABLE BrokerWebsiteMediaCarousel_Slides DROP COLUMN SlideOrigin;
GO
*/


-- =====================================================================
-- Partial rollback is usually the better answer
--
-- The application tolerates the schema being ahead of it: every column added
-- here is additive, and every procedure keeps its previous output plus extra
-- columns. So if the sync service misbehaves, stopping the service is a complete
-- mitigation - the schema can stay.
--
-- Full rollback is only needed if one of the procedure changes itself turns out
-- to be the problem.
-- =====================================================================
