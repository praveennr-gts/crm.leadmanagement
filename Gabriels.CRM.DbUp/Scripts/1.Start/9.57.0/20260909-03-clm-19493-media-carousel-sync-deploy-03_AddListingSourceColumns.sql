-- =====================================================================
-- 03 - ListingSource column on both display option tables
--
-- Records which set of listings a carousel is built from: the user's own
-- ("AgentListings") or the brokerage's ("BrokerListings").
--
-- It sits on the display option row beside AutoActivate and
-- UseMediaInRandomOrder, which is what the carousel UI and the sync service
-- both already read.
--
-- Runs before the procedures that reference it (07) and before the sync's
-- driver query (13), so each of those is written once against a column that
-- already exists.
--
-- No downtime. Safe to re-run.
-- =====================================================================

IF COL_LENGTH('AgentWebsiteMediaCarousel_DisplayOption', 'ListingSource') IS NULL
BEGIN
	ALTER TABLE AgentWebsiteMediaCarousel_DisplayOption
		ADD ListingSource VARCHAR(20) NOT NULL
			CONSTRAINT DF_AWMCDO_ListingSource DEFAULT ('AgentListings');
	PRINT 'Added ListingSource to AgentWebsiteMediaCarousel_DisplayOption.';
END
ELSE
BEGIN
	PRINT 'ListingSource already present on AgentWebsiteMediaCarousel_DisplayOption.';
END
GO

IF COL_LENGTH('BrokerWebsiteMediaCarousel_DisplayOption', 'ListingSource') IS NULL
BEGIN
	ALTER TABLE BrokerWebsiteMediaCarousel_DisplayOption
		ADD ListingSource VARCHAR(20) NOT NULL
			CONSTRAINT DF_BWMCDO_ListingSource DEFAULT ('AgentListings');
	PRINT 'Added ListingSource to BrokerWebsiteMediaCarousel_DisplayOption.';
END
ELSE
BEGIN
	PRINT 'ListingSource already present on BrokerWebsiteMediaCarousel_DisplayOption.';
END
GO

-- No backfill needed: the default covers existing rows, and every carousel that
-- exists today was built from its owner's own listings - there was no other option.

-- Verify
SELECT t.name AS TableName, c.name AS ColumnName, TYPE_NAME(c.user_type_id) AS DataType,
	c.is_nullable, dc.definition AS DefaultConstraint
FROM sys.columns c
INNER JOIN sys.tables t ON t.object_id = c.object_id
LEFT JOIN sys.default_constraints dc ON dc.parent_object_id = c.object_id
	AND dc.parent_column_id = c.column_id
WHERE c.name = 'ListingSource'
	AND t.name IN ('AgentWebsiteMediaCarousel_DisplayOption', 'BrokerWebsiteMediaCarousel_DisplayOption');
GO
