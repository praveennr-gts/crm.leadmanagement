-- =====================================================================
-- 00 - Pre-deployment checks
--
-- Read-only. Changes nothing. Run this first and keep the output: it records
-- what the environment looked like beforehand, and three of the results decide
-- whether the deployment can proceed as scripted.
-- =====================================================================

SET NOCOUNT ON;
GO

PRINT '=== 1. Objects this deployment expects to already exist ===';
PRINT '    Anything reported as MISSING means the deployment cannot run as scripted.';

SELECT expected.ObjectName, expected.ObjectType,
	CASE WHEN OBJECT_ID(expected.ObjectName) IS NOT NULL
			OR EXISTS (SELECT 1 FROM sys.types WHERE name = PARSENAME(expected.ObjectName, 1) AND is_table_type = 1)
		THEN 'present' ELSE 'MISSING' END AS Status
FROM (VALUES
	('dbo.AgentWebsiteMediaCarousel_Slides', 'table'),
	('dbo.BrokerWebsiteMediaCarousel_Slides', 'table'),
	('dbo.AgentWebsiteMediaCarousel_DisplayOption', 'table'),
	('dbo.BrokerWebsiteMediaCarousel_DisplayOption', 'table'),
	('dbo.SlideTVP', 'table type'),
	('dbo.usp_CRM_AgentWebsiteMediaCarousel_SaveSlides', 'procedure'),
	('dbo.usp_CRM_BrokerWebsiteMediaCarousel_SaveSlides', 'procedure'),
	('dbo.usp_CRM_AgentWebsiteMediaCarousel_GetSlides', 'procedure'),
	('dbo.usp_CRM_BrokerWebsiteMediaCarousel_GetSlides', 'procedure'),
	('dbo.usp_CRM_AgentWebsiteMediaCarousel_GetDisplayOption', 'procedure'),
	('dbo.usp_CRM_BrokerWebsiteMediaCarousel_GetDisplayOption', 'procedure'),
	('dbo.usp_CRM_AgentWebsiteMediaCarousel_SetDisplayOption', 'procedure'),
	('dbo.usp_CRM_BrokerWebsiteMediaCarousel_SetDisplayOption', 'procedure'),
	('dbo.usp_GetActiveAgentsAndBrokers', 'procedure'),
	('dbo.BrokerWebsite_Active', 'view or table'),
	('dbo.AgentWebsite_Active', 'view or table'),
	('dbo.Cache_ParentAccounts', 'view or table'),
	('dbo.vw_AppUser_AppUserContexts', 'view'),
	('dbo.AppUser_Contexts', 'table'),
	('dbo.Configuration_Website_Settings', 'table')
) AS expected(ObjectName, ObjectType)
ORDER BY Status DESC, expected.ObjectName;
GO


PRINT '';
PRINT '=== 2. Everything that depends on dbo.SlideTVP ===';
PRINT '    Scripts 04-05 drop and recreate the type, so every procedure listed here';
PRINT '    must be dropped first and recreated afterwards. Two are handled by the';
PRINT '    scripts; anything else in this list is unexpected and must be scripted';
PRINT '    before the deployment starts.';

SELECT OBJECT_SCHEMA_NAME(object_id) + '.' + OBJECT_NAME(object_id) AS DependentObject
FROM sys.sql_modules
WHERE definition LIKE '%SlideTVP%'
	AND definition NOT LIKE '%SlideTVP_AgentWebsite%'
ORDER BY DependentObject;

PRINT '    Expected exactly two: usp_CRM_AgentWebsiteMediaCarousel_SaveSlides';
PRINT '                     and usp_CRM_BrokerWebsiteMediaCarousel_SaveSlides';
GO


PRINT '';
PRINT '=== 3. Current SlideTVP definition ===';
PRINT '    Script 04 recreates this type. Compare the output against the CREATE TYPE';
PRINT '    in that script - it should match exactly, plus SlideOrigin at the end.';

SELECT c.column_id, c.name, TYPE_NAME(c.user_type_id) AS DataType, c.max_length, c.is_nullable
FROM sys.table_types tt
INNER JOIN sys.columns c ON c.object_id = tt.type_table_object_id
WHERE tt.name = 'SlideTVP'
ORDER BY c.column_id;
GO


PRINT '';
PRINT '=== 4. Columns this deployment adds - none should exist yet ===';

SELECT t.name AS TableName, c.name AS ColumnName, 'already present' AS Status
FROM sys.columns c
INNER JOIN sys.tables t ON t.object_id = c.object_id
WHERE (c.name = 'SlideOrigin' AND t.name IN ('AgentWebsiteMediaCarousel_Slides', 'BrokerWebsiteMediaCarousel_Slides'))
	OR (c.name = 'ListingSource' AND t.name IN ('AgentWebsiteMediaCarousel_DisplayOption', 'BrokerWebsiteMediaCarousel_DisplayOption'));

PRINT '    No rows is the expected result on a clean environment. Rows here mean part';
PRINT '    of the deployment has already been applied - every script is written to be';
PRINT '    re-runnable, so this is informational rather than a blocker.';
GO


PRINT '';
PRINT '=== 5. Volume, for sizing the backfill in script 02 ===';

SELECT 'AgentWebsiteMediaCarousel_Slides' AS TableName, COUNT(*) AS Rows
FROM AgentWebsiteMediaCarousel_Slides
UNION ALL
SELECT 'BrokerWebsiteMediaCarousel_Slides', COUNT(*)
FROM BrokerWebsiteMediaCarousel_Slides;

PRINT '    Script 02 updates every row in batches of 5,000.';
GO


PRINT '';
PRINT '=== 6. Existing indexes on the slide tables ===';
PRINT '    Script 08 adds one index per table, guarded by name. If an equivalent index';
PRINT '    already exists under a different name, skip script 08 rather than duplicate it.';

EXEC sp_helpindex 'AgentWebsiteMediaCarousel_Slides';
EXEC sp_helpindex 'BrokerWebsiteMediaCarousel_Slides';
GO


PRINT '';
PRINT '=== 7. IdWebsite resolution - the two sources must agree ===';
PRINT '    usp_GetActiveAgentsAndBrokers reads IdWebsite from BrokerWebsite_Active;';
PRINT '    the snapshot procedures resolve it through Cache_ParentAccounts, matching';
PRINT '    the existing broker slide procedures.';
PRINT '    Any rows below mean the two disagree for that broker, and the service would';
PRINT '    write audit rows against one website and snapshots against another.';

SELECT bwa.IdAppUser, bwa.IdWebsite AS FromActiveView, resolved.IdWebsite AS FromContexts
FROM BrokerWebsite_Active bwa
OUTER APPLY (
	SELECT TOP 1 CPA.IdWebsite
	FROM Cache_ParentAccounts CPA WITH (NOLOCK)
	INNER JOIN vw_AppUser_AppUserContexts AUC WITH (NOLOCK)
		ON CPA.IdAccountGroup = AUC.IdAccountGroup
		AND CPA.IdAccount = AUC.IdAccount
	WHERE AUC.IdAppUser = bwa.IdAppUser
	ORDER BY CPA.IdWebsite
	) resolved
WHERE ISNULL(resolved.IdWebsite, -1) <> bwa.IdWebsite;

PRINT '    No rows is the expected result.';
GO


PRINT '';
PRINT '=== 8. Repeat rows from the driver query ===';
PRINT '    usp_GetActiveAgentsAndBrokers joins AppUser_Contexts, so a user with several';
PRINT '    contexts is returned once per context. The service skips the repeats, but if';
PRINT '    this returns a lot of rows the IsDefault filter in script 13 is worth enabling.';

SELECT TOP 20 IdAppUser, COUNT(*) AS ContextRows
FROM AppUser_Contexts WITH (NOLOCK)
GROUP BY IdAppUser
HAVING COUNT(*) > 1
ORDER BY COUNT(*) DESC;
GO
