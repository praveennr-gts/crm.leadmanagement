-- =====================================================================
-- Media Carousel - SlideOrigin backfill
--
-- Run once, AFTER 001_AlterExistingMediaCarouselObjects.sql has added the
-- column and BEFORE the sync service is enabled.
--
-- Every slide that predates the column was put there by a person - an agent or
-- a broker choosing it in the UI - so it is AgentSelected. The three system
-- origins (BrokerFallback, InheritedFromDefaultAgent, AutoActivated) only ever
-- come from code that did not exist yet.
--
-- Why it matters: mutual exclusivity deletes slides marked BrokerFallback or
-- InheritedFromDefaultAgent when an agent's own listings arrive. NULL is not
-- one of those, so unbackfilled rows are already safe - but "safe because the
-- value is missing" and "safe because we recorded what it is" are different
-- things, and only the second survives someone later writing
-- ISNULL(SlideOrigin, 'BrokerFallback') or similar.
--
-- Safe to re-run: only NULL rows are touched.
-- Batched: keeps the transaction log small and avoids lock escalation on
-- tables that may hold millions of rows.
-- =====================================================================

SET NOCOUNT ON;
GO

DECLARE @BatchSize INT = 5000;
DECLARE @Rows INT = 1;
DECLARE @TotalAgent BIGINT = 0;
DECLARE @TotalBroker BIGINT = 0;

-- ---------------------------------------------------------------------
-- Before
-- ---------------------------------------------------------------------
SELECT 'Before - agent' AS Scope,
	COUNT(*) AS TotalSlides,
	SUM(CASE WHEN SlideOrigin IS NULL THEN 1 ELSE 0 END) AS NullSlideOrigin
FROM AgentWebsiteMediaCarousel_Slides;

SELECT 'Before - broker' AS Scope,
	COUNT(*) AS TotalSlides,
	SUM(CASE WHEN SlideOrigin IS NULL THEN 1 ELSE 0 END) AS NullSlideOrigin
FROM BrokerWebsiteMediaCarousel_Slides;

-- ---------------------------------------------------------------------
-- Agent carousels
-- ---------------------------------------------------------------------
WHILE @Rows > 0
BEGIN
	UPDATE TOP (@BatchSize) AgentWebsiteMediaCarousel_Slides
	SET SlideOrigin = 'AgentSelected'
	WHERE SlideOrigin IS NULL;

	SET @Rows = @@ROWCOUNT;
	SET @TotalAgent += @Rows;
END

-- ---------------------------------------------------------------------
-- Broker carousels
--
-- Brokers curate their own carousel by hand, so their slides are AgentSelected
-- too - the origin records "chosen by a person", not which role that person had.
-- ---------------------------------------------------------------------
SET @Rows = 1;

WHILE @Rows > 0
BEGIN
	UPDATE TOP (@BatchSize) BrokerWebsiteMediaCarousel_Slides
	SET SlideOrigin = 'AgentSelected'
	WHERE SlideOrigin IS NULL;

	SET @Rows = @@ROWCOUNT;
	SET @TotalBroker += @Rows;
END

PRINT 'Agent slides backfilled:  ' + CAST(@TotalAgent AS VARCHAR(20));
PRINT 'Broker slides backfilled: ' + CAST(@TotalBroker AS VARCHAR(20));
GO

-- ---------------------------------------------------------------------
-- After - both NullSlideOrigin columns must read 0
-- ---------------------------------------------------------------------
SELECT 'After - agent' AS Scope,
	COUNT(*) AS TotalSlides,
	SUM(CASE WHEN SlideOrigin IS NULL THEN 1 ELSE 0 END) AS NullSlideOrigin
FROM AgentWebsiteMediaCarousel_Slides;

SELECT 'After - broker' AS Scope,
	COUNT(*) AS TotalSlides,
	SUM(CASE WHEN SlideOrigin IS NULL THEN 1 ELSE 0 END) AS NullSlideOrigin
FROM BrokerWebsiteMediaCarousel_Slides;

-- Distribution check. Immediately after the backfill everything is
-- AgentSelected; after a few nightly runs AutoActivated and BrokerFallback
-- start appearing, which is a cheap way to confirm the service is writing the
-- column at all.
SELECT 'Agent' AS Scope, ISNULL(SlideOrigin, '(null)') AS SlideOrigin, COUNT(*) AS Slides
FROM AgentWebsiteMediaCarousel_Slides
GROUP BY SlideOrigin
UNION ALL
SELECT 'Broker', ISNULL(SlideOrigin, '(null)'), COUNT(*)
FROM BrokerWebsiteMediaCarousel_Slides
GROUP BY SlideOrigin
ORDER BY Scope, SlideOrigin;
GO


-- =====================================================================
-- OPTIONAL - lock the column down once the backfill is verified
--
-- A default plus NOT NULL means no future insert can leave the origin blank,
-- whatever writes it. Only run this after both NullSlideOrigin counts read 0,
-- and only if you are confident nothing else inserts slides without setting it.
--
-- ! Skip this if any code path outside the SaveSlides procs writes to these
--   tables directly - NOT NULL will start failing those inserts.
-- =====================================================================

/*
ALTER TABLE AgentWebsiteMediaCarousel_Slides
	ADD CONSTRAINT DF_AWMCS_SlideOrigin DEFAULT ('AgentSelected') FOR SlideOrigin;
GO

ALTER TABLE BrokerWebsiteMediaCarousel_Slides
	ADD CONSTRAINT DF_BWMCS_SlideOrigin DEFAULT ('AgentSelected') FOR SlideOrigin;
GO

ALTER TABLE AgentWebsiteMediaCarousel_Slides
	ALTER COLUMN SlideOrigin VARCHAR(40) NOT NULL;
GO

ALTER TABLE BrokerWebsiteMediaCarousel_Slides
	ALTER COLUMN SlideOrigin VARCHAR(40) NOT NULL;
GO
*/


-- =====================================================================
-- UNDO
--
-- There is no precise rollback once the service has run, because a slide the
-- service later marks AutoActivated is indistinguishable from one this script
-- set - both are just values in the column. The statements below reset
-- everything, which is only correct BEFORE the first sync run.
-- =====================================================================

/*
UPDATE AgentWebsiteMediaCarousel_Slides SET SlideOrigin = NULL WHERE SlideOrigin = 'AgentSelected';
UPDATE BrokerWebsiteMediaCarousel_Slides SET SlideOrigin = NULL WHERE SlideOrigin = 'AgentSelected';
GO
*/
