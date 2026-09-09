-- =====================================================================
-- 01 - SlideOrigin column on both slide tables
--
-- Records how a slide got onto a carousel: AgentSelected,
-- InheritedFromDefaultAgent, BrokerFallback or AutoActivated.
--
-- The sync removes brokerage-sourced slides once an agent has listings of
-- their own, so this has to be recorded rather than inferred.
--
-- Safe to re-run.
-- =====================================================================

IF COL_LENGTH('AgentWebsiteMediaCarousel_Slides', 'SlideOrigin') IS NULL
BEGIN
	ALTER TABLE AgentWebsiteMediaCarousel_Slides ADD SlideOrigin VARCHAR(40) NULL;
	PRINT 'Added SlideOrigin to AgentWebsiteMediaCarousel_Slides.';
END
ELSE
BEGIN
	PRINT 'SlideOrigin already present on AgentWebsiteMediaCarousel_Slides.';
END
GO

IF COL_LENGTH('BrokerWebsiteMediaCarousel_Slides', 'SlideOrigin') IS NULL
BEGIN
	ALTER TABLE BrokerWebsiteMediaCarousel_Slides ADD SlideOrigin VARCHAR(40) NULL;
	PRINT 'Added SlideOrigin to BrokerWebsiteMediaCarousel_Slides.';
END
ELSE
BEGIN
	PRINT 'SlideOrigin already present on BrokerWebsiteMediaCarousel_Slides.';
END
GO

-- Verify
SELECT t.name AS TableName, c.name AS ColumnName, TYPE_NAME(c.user_type_id) AS DataType, c.is_nullable
FROM sys.columns c
INNER JOIN sys.tables t ON t.object_id = c.object_id
WHERE c.name = 'SlideOrigin'
	AND t.name IN ('AgentWebsiteMediaCarousel_Slides', 'BrokerWebsiteMediaCarousel_Slides');
GO
