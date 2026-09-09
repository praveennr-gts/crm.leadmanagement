-- =====================================================================
-- 06 - Supporting indexes on the slide tables
--
-- Two access patterns get much heavier once the sync runs nightly:
--   * GetSlides for one user, filtered by Type, ordered by OrderNo - several
--     times per user per run
--   * the slide counts in usp_GetActiveAgentsAndBrokers, which aggregate every
--     slide for every active user in one query (script 10)
--
-- Check what already exists before running; the guards below only test for these
-- specific names, so a differently-named equivalent index would be duplicated:
--
--     EXEC sp_helpindex 'AgentWebsiteMediaCarousel_Slides';
--     EXEC sp_helpindex 'BrokerWebsiteMediaCarousel_Slides';
-- =====================================================================

IF NOT EXISTS (SELECT 1 FROM sys.indexes
	WHERE name = 'IX_AWMCS_IdAppUser_Type_Active'
		AND object_id = OBJECT_ID('AgentWebsiteMediaCarousel_Slides'))
BEGIN
	CREATE INDEX IX_AWMCS_IdAppUser_Type_Active
		ON AgentWebsiteMediaCarousel_Slides (IdAppuser, [Type], [Active])
		INCLUDE ([OrderNo], [IdListing], [SlideOrigin]);
	PRINT 'Created IX_AWMCS_IdAppUser_Type_Active.';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
	WHERE name = 'IX_BWMCS_IdWebsite_Type_Active'
		AND object_id = OBJECT_ID('BrokerWebsiteMediaCarousel_Slides'))
BEGIN
	CREATE INDEX IX_BWMCS_IdWebsite_Type_Active
		ON BrokerWebsiteMediaCarousel_Slides (IdWebsite, [Type], [Active])
		INCLUDE ([OrderNo], [IdListing], [SlideOrigin]);
	PRINT 'Created IX_BWMCS_IdWebsite_Type_Active.';
END
GO
