-- =====================================================================
-- 99 - Post-deployment verification
--
-- Read-only. Run after script 13. Every check states its expected result;
-- anything else means a script did not take.
-- =====================================================================

SET NOCOUNT ON;
GO

PRINT '=== 1. New objects - expect 3 tables, 2 views, 3 types, 12 procedures ===';

SELECT 'table' AS Kind, name AS ObjectName FROM sys.tables
WHERE name IN ('MediaCarouselFeedSnapshots', 'MediaCarouselSyncAudit', 'MediaCarouselSyncRuns')
UNION ALL
SELECT 'view', name FROM sys.views
WHERE name IN ('BrokerWebsite_Active', 'AgentWebsite_Active')
UNION ALL
SELECT 'type', name FROM sys.types
WHERE name IN ('SlideTVP', 'FeedSnapshotTVP', 'MediaCarouselSyncAuditTVP') AND is_table_type = 1
UNION ALL
SELECT 'procedure', name FROM sys.procedures
WHERE name IN (
		'usp_CRM_MediaCarouselSync_ResolveIdWebsite',
		'usp_CRM_MediaCarouselSync_GetLatestSnapshot',
		'usp_CRM_MediaCarouselSync_SaveSnapshot',
		'usp_CRM_MediaCarouselSync_PurgeSnapshots',
		'usp_CRM_MediaCarouselSync_SaveAuditEntries',
		'usp_CRM_MediaCarouselSync_StartRun',
		'usp_CRM_MediaCarouselSync_CompleteRun',
		'usp_GetActiveAgentsAndBrokers',
		'usp_CRM_AgentWebsiteMediaCarousel_SaveSlides',
		'usp_CRM_BrokerWebsiteMediaCarousel_SaveSlides',
		'usp_CRM_AgentWebsiteMediaCarousel_GetSlides',
		'usp_CRM_BrokerWebsiteMediaCarousel_GetSlides')
ORDER BY Kind, ObjectName;
GO


PRINT '';
PRINT '=== 2. New columns - expect 4 rows ===';

SELECT t.name AS TableName, c.name AS ColumnName, TYPE_NAME(c.user_type_id) AS DataType, c.is_nullable
FROM sys.columns c
INNER JOIN sys.tables t ON t.object_id = c.object_id
WHERE (c.name = 'SlideOrigin' AND t.name IN ('AgentWebsiteMediaCarousel_Slides', 'BrokerWebsiteMediaCarousel_Slides'))
	OR (c.name = 'ListingSource' AND t.name IN ('AgentWebsiteMediaCarousel_DisplayOption', 'BrokerWebsiteMediaCarousel_DisplayOption'))
ORDER BY t.name, c.name;
GO


PRINT '';
PRINT '=== 3. SlideTVP - expect 11 columns, SlideOrigin last ===';

SELECT c.column_id, c.name, TYPE_NAME(c.user_type_id) AS DataType, c.max_length
FROM sys.table_types tt
INNER JOIN sys.columns c ON c.object_id = tt.type_table_object_id
WHERE tt.name = 'SlideTVP'
ORDER BY c.column_id;
GO


PRINT '';
PRINT '=== 4. Backfill - expect 0 null origins on both tables ===';

SELECT 'AgentWebsiteMediaCarousel_Slides' AS TableName,
	SUM(CASE WHEN SlideOrigin IS NULL THEN 1 ELSE 0 END) AS NullOrigins,
	COUNT(*) AS TotalRows
FROM AgentWebsiteMediaCarousel_Slides
UNION ALL
SELECT 'BrokerWebsiteMediaCarousel_Slides',
	SUM(CASE WHEN SlideOrigin IS NULL THEN 1 ELSE 0 END),
	COUNT(*)
FROM BrokerWebsiteMediaCarousel_Slides;
GO


PRINT '';
PRINT '=== 5. Procedures carry the new columns - expect yes on every row ===';

SELECT p.name AS ProcedureName,
	CASE WHEN m.definition LIKE '%SlideOrigin%' THEN 'yes' ELSE 'NO' END AS HasSlideOrigin,
	CASE WHEN p.name LIKE '%GetSlides' AND m.definition NOT LIKE '%[[]Location]%' THEN 'NO' ELSE 'yes' END AS HasLocation
FROM sys.procedures p
INNER JOIN sys.sql_modules m ON m.object_id = p.object_id
WHERE p.name IN (
		'usp_CRM_AgentWebsiteMediaCarousel_SaveSlides',
		'usp_CRM_BrokerWebsiteMediaCarousel_SaveSlides',
		'usp_CRM_AgentWebsiteMediaCarousel_GetSlides',
		'usp_CRM_BrokerWebsiteMediaCarousel_GetSlides')
ORDER BY p.name;

SELECT p.name AS ProcedureName,
	CASE WHEN m.definition LIKE '%ListingSource%' THEN 'yes' ELSE 'NO' END AS HasListingSource
FROM sys.procedures p
INNER JOIN sys.sql_modules m ON m.object_id = p.object_id
WHERE p.name IN (
		'usp_CRM_AgentWebsiteMediaCarousel_GetDisplayOption',
		'usp_CRM_BrokerWebsiteMediaCarousel_GetDisplayOption',
		'usp_CRM_AgentWebsiteMediaCarousel_SetDisplayOption',
		'usp_CRM_BrokerWebsiteMediaCarousel_SetDisplayOption',
		'usp_GetActiveAgentsAndBrokers')
ORDER BY p.name;
GO


PRINT '';
PRINT '=== 6. Driver query - shape and volume ===';
PRINT '    Load into a temp table so the results can be checked without running it twice.';

IF OBJECT_ID('tempdb..#ActiveUsers') IS NOT NULL
	DROP TABLE #ActiveUsers;

CREATE TABLE #ActiveUsers
(
	IdAppUser INT,
	IdWebsite INT,
	IsAgent BIT,
	AutoActivateEnabled BIT,
	UseMediaInRandomOrder BIT,
	ListingSource VARCHAR(20),
	ActiveSlidesCount INT,
	ListingSlidesCount INT,
	ContextAccounts NVARCHAR(MAX),
	IdAccountGroup INT,
	IdAgent NVARCHAR(50),
	IdAppUserContext INT,
	ListingsQueryAccountFilterType INT,
	PrivateListingsQueryAccountFilterType INT,
	ClientIdWebsite INT,
	CorpWebsiteAccountHierarchy NVARCHAR(MAX),
	WebsiteUrl NVARCHAR(500),
	WebsiteAccountHierarchy NVARCHAR(MAX)
);

INSERT INTO #ActiveUsers
EXEC usp_GetActiveAgentsAndBrokers;

-- 6a. Totals. Zero rows means the _Active views matched nobody - see script 12b's
--     verification for which predicate is wrong for this environment.
SELECT COUNT(*) AS TotalRows,
	SUM(CASE WHEN IsAgent = 1 THEN 1 ELSE 0 END) AS AgentRows,
	SUM(CASE WHEN IsAgent = 0 THEN 1 ELSE 0 END) AS BrokerRows,
	SUM(CASE WHEN AutoActivateEnabled = 1 THEN 1 ELSE 0 END) AS AutoActivateOn
FROM #ActiveUsers;

-- 6b. ContextAccounts must be populated. A table full of nulls means the subquery
--     is still pointing at the wrong column - the service would then run the
--     listings query with no account filter.
SELECT COUNT(*) AS TotalRows,
	SUM(CASE WHEN ContextAccounts IS NULL OR LTRIM(RTRIM(ContextAccounts)) = '' THEN 1 ELSE 0 END) AS EmptyContextAccounts
FROM #ActiveUsers;

-- 6c. Repeat rows. Expect ZERO - script 13 picks one context per user. Anything else
--     means a user is in both views, which their RecordType predicates should prevent.
SELECT COUNT(*) AS UsersReturnedMoreThanOnce
FROM (SELECT IdAppUser FROM #ActiveUsers GROUP BY IdAppUser HAVING COUNT(*) > 1) repeats;

-- 6d. Brokerages with several admin rows. Expected - the service processes the first
--     per IdWebsite and skips the rest.
SELECT COUNT(*) AS BrokeragesWithSeveralAdmins
FROM (SELECT IdWebsite FROM #ActiveUsers WHERE IsAgent = 0 GROUP BY IdWebsite HAVING COUNT(*) > 1) shared;

-- 6e. Listing source spread. Everything should read AgentListings on day one.
SELECT ListingSource, COUNT(*) AS Rows
FROM #ActiveUsers
GROUP BY ListingSource;

-- 6f. Slide counts must be populated, or the fallback trigger misfires: a carousel
--     wrongly reported as having no active slides gets filled with brokerage listings.
SELECT SUM(CASE WHEN ActiveSlidesCount > 0 THEN 1 ELSE 0 END) AS UsersWithActiveSlides,
	SUM(CASE WHEN ListingSlidesCount > 0 THEN 1 ELSE 0 END) AS UsersWithListingSlides,
	COUNT(*) AS TotalRows
FROM #ActiveUsers;

DROP TABLE #ActiveUsers;
GO


PRINT '';
PRINT '=== 7. New tables should be empty until the service runs ===';

SELECT 'MediaCarouselFeedSnapshots' AS TableName, COUNT(*) AS Rows FROM MediaCarouselFeedSnapshots
UNION ALL
SELECT 'MediaCarouselSyncAudit', COUNT(*) FROM MediaCarouselSyncAudit
UNION ALL
SELECT 'MediaCarouselSyncRuns', COUNT(*) FROM MediaCarouselSyncRuns;
GO
