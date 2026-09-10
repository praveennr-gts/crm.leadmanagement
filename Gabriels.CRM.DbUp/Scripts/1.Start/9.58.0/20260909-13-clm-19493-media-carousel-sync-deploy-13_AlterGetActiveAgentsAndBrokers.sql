-- =====================================================================
-- 13 - usp_GetActiveAgentsAndBrokers
--
-- The one query the sync runs per execution. Everything needed to process a user
-- comes from here, so no per-user round trips are needed for configuration.
--
-- CHANGES FROM THE CURRENT VERSION
--
-- Fixed
--   * the ContextAccounts subquery matched AC.IdAppUser against a.IdWebsite. Two
--     unrelated ids compared, so the result was normally NULL and occasionally
--     another user's account hierarchies. Those values build the account filter
--     for the listings query, so a wrong value silently changes which listings
--     the feed returns - and therefore which slides get created and deleted.
--   * aliased to ContextAccounts. Dapper maps by name, so
--     ContextAccountsAccountHierarchiesCSV never reached the entity.
--   * Configuration_Website_Settings and the DisplayOption tables are LEFT JOINs
--     now. As INNER JOINs, a user missing either row vanished from the result and
--     was never synced - their delisted properties would stay up forever and
--     nothing in the run log would show a gap. The ISNULL() calls around
--     cws.* already implied the intent to tolerate missing rows.
--   * a missing DisplayOption row reads exactly as the UI shows it. The business
--     layer's GetDisplayOptionAsync returns constructor defaults when there is no
--     row (AutoActivate on, random order off, agent listings), and the broker
--     procedure first falls back to the IdWebsite = 0 defaults row. Both fallbacks
--     are reproduced here. Before this, a missing row read as AutoActivate = 0, so
--     an agent could see "Auto Activate: on" in the carousel settings and get no
--     auto-activation from the nightly run - 75 agents on staging were in that
--     state. They are now opted in, which is what the UI was already telling them.
--   * UNION ALL instead of UNION. The branches read different source views and
--     cannot overlap, so the distinct sort only cost a sort of every row -
--     including two NVARCHAR(MAX) hierarchy strings.
--
-- Added
--   * UseMediaInRandomOrder - selects the slide insertion strategy per user
--   * ActiveSlidesCount / ListingSlidesCount - replace a per-user round trip.
--     ActiveSlidesCount drives the fallback trigger, ListingSlidesCount the Auto
--     Activate re-enable rule; both are then tracked in memory as slides change.
--   * ListingSource - read from the display option row (added by script 03)
--
-- Dropped
--   * the MediaCarousel_Settings join and its three columns. FeedListingIds is
--     replaced by MediaCarouselFeedSnapshots, and MediaCarouselListingsAdded /
--     Removed were never read. Dropping the join also removes another way for a
--     user to disappear from the result.
--   * RecordType, which IsAgent is already derived from.
--
--   * one row per user. The previous INNER JOIN on AppUser_Contexts returned a user
--     once per context (staging has users with four). Replaced by a CROSS APPLY
--     that picks a single context per user: the default one where flagged,
--     otherwise the first active one. Nobody drops out for lacking a default, and
--     nobody comes back twice. The service's duplicate-row guard stays as a safety
--     net and should now never fire.
--
-- Depends on
--   * BrokerWebsite_Active and AgentWebsite_Active as VIEWS - script 12b. On dev
--     they were empty hand-made tables; this query had never run against data.
-- =====================================================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_GetActiveAgentsAndBrokers]
AS
BEGIN
	SET NOCOUNT ON;

	-- ---------------------------------------------------------------------
	-- Brokers. Carousel, display options and slides all key on IdWebsite.
	-- ---------------------------------------------------------------------
	SELECT a.IdAppUser
		,a.IdWebsite
		,CASE WHEN b.RecordType = 2 THEN 1 ELSE 0 END                        AS IsAgent
		,ISNULL(d.AutoActivate, ISNULL(dd.AutoActivate, 1))                  AS AutoActivateEnabled
		,ISNULL(d.UseMediaInRandomOrder, ISNULL(dd.UseMediaInRandomOrder, 0)) AS UseMediaInRandomOrder
		,ISNULL(d.ListingSource, ISNULL(dd.ListingSource, 'AgentListings'))  AS ListingSource
		,ISNULL(sc.ActiveSlidesCount, 0)                                     AS ActiveSlidesCount
		,ISNULL(sc.ListingSlidesCount, 0)                                    AS ListingSlidesCount
		,STUFF((
				SELECT ',' + AC.AccountHierarchy
				FROM AppUser_Contexts AC WITH (NOLOCK)
				WHERE AC.IdAppUser = a.IdAppUser
				FOR XML PATH('')
				), 1, 1, '')                                                 AS ContextAccounts
		,b.IdAccountGroup
		,CASE WHEN b.RecordType = 2 THEN b.IdAgent ELSE NULL END             AS IdAgent
		,b.IdAppUserContext
		,ISNULL(cws.ListingsQueryAccountFilterType, 1)                       AS ListingsQueryAccountFilterType
		,ISNULL(cws.PrivateListingsQueryAccountFilterType, 1)                AS PrivateListingsQueryAccountFilterType
		,cp.ClientIdWebsite
		,cp.AccountHierarchy                                                 AS CorpWebsiteAccountHierarchy
		,cp.WebsiteURL                                                       AS WebsiteUrl
		,cp.AccountHierarchy                                                 AS WebsiteAccountHierarchy
	FROM [BrokerWebsite_Active] a
	CROSS APPLY (
		SELECT TOP 1 c.IdAccountGroup, c.IdAccount, c.RecordType, c.IdAgent, c.IdAppUserContext
		FROM AppUser_Contexts c WITH (NOLOCK)
		WHERE c.IdAppUser = a.IdAppUser
		ORDER BY c.IsDefault DESC, c.IsActive DESC, c.IdAppUserContext
		) b
	LEFT JOIN BrokerWebsiteMediaCarousel_DisplayOption d ON a.IdWebsite = d.IdWebsite
	-- The system defaults row, which usp_CRM_BrokerWebsiteMediaCarousel_GetDisplayOption serves
	-- to any brokerage without a row of its own. Read here so the sync sees what the UI sees.
	LEFT JOIN BrokerWebsiteMediaCarousel_DisplayOption dd ON dd.IdWebsite = 0
	LEFT JOIN dbo.Configuration_Website_Settings cws ON cws.IdWebsite = a.IdWebsite
	INNER JOIN Cache_ParentAccounts cp ON b.IdAccountGroup = cp.IdAccountGroup
		AND b.IdAccount = cp.IdAccount
	OUTER APPLY (
		SELECT SUM(CASE WHEN s.[Active] = 'Y' THEN 1 ELSE 0 END)      AS ActiveSlidesCount
			,SUM(CASE WHEN s.[Type] = 'listing' THEN 1 ELSE 0 END)    AS ListingSlidesCount
		FROM BrokerWebsiteMediaCarousel_Slides s WITH (NOLOCK)
		WHERE s.IdWebsite = a.IdWebsite
		) sc

	UNION ALL

	-- ---------------------------------------------------------------------
	-- Agents. Carousel, display options and slides all key on IdAppUser.
	-- ---------------------------------------------------------------------
	SELECT a.IdAppUser
		,a.IdWebsite
		,CASE WHEN b.RecordType = 2 THEN 1 ELSE 0 END                        AS IsAgent
		,ISNULL(d.AutoActivate, 1)                                           AS AutoActivateEnabled
		,ISNULL(d.UseMediaInRandomOrder, 0)                                  AS UseMediaInRandomOrder
		,ISNULL(d.ListingSource, 'AgentListings')                            AS ListingSource
		,ISNULL(sc.ActiveSlidesCount, 0)                                     AS ActiveSlidesCount
		,ISNULL(sc.ListingSlidesCount, 0)                                    AS ListingSlidesCount
		,STUFF((
				SELECT ',' + AC.AccountHierarchy
				FROM AppUser_Contexts AC WITH (NOLOCK)
				WHERE AC.IdAppUser = a.IdAppUser
				FOR XML PATH('')
				), 1, 1, '')                                                 AS ContextAccounts
		,b.IdAccountGroup
		,CASE WHEN b.RecordType = 2 THEN b.IdAgent ELSE NULL END             AS IdAgent
		,b.IdAppUserContext
		,ISNULL(cws.ListingsQueryAccountFilterType, 1)                       AS ListingsQueryAccountFilterType
		,ISNULL(cws.PrivateListingsQueryAccountFilterType, 1)                AS PrivateListingsQueryAccountFilterType
		,cp.ClientIdWebsite
		,cp.AccountHierarchy                                                 AS CorpWebsiteAccountHierarchy
		,cp.WebsiteURL                                                       AS WebsiteUrl
		,cp.AccountHierarchy                                                 AS WebsiteAccountHierarchy
	FROM [AgentWebsite_Active] a
	CROSS APPLY (
		SELECT TOP 1 c.IdAccountGroup, c.IdAccount, c.RecordType, c.IdAgent, c.IdAppUserContext
		FROM AppUser_Contexts c WITH (NOLOCK)
		WHERE c.IdAppUser = a.IdAppUser
		ORDER BY c.IsDefault DESC, c.IsActive DESC, c.IdAppUserContext
		) b
	LEFT JOIN AgentWebsiteMediaCarousel_DisplayOption d ON a.IdAppUser = d.IdAppUser
	LEFT JOIN dbo.Configuration_Website_Settings cws ON cws.IdWebsite = a.IdWebsite
	INNER JOIN Cache_ParentAccounts cp ON b.IdAccountGroup = cp.IdAccountGroup
		AND b.IdAccount = cp.IdAccount
	OUTER APPLY (
		SELECT SUM(CASE WHEN s.[Active] = 'Y' THEN 1 ELSE 0 END)      AS ActiveSlidesCount
			,SUM(CASE WHEN s.[Type] = 'listing' THEN 1 ELSE 0 END)    AS ListingSlidesCount
		FROM AgentWebsiteMediaCarousel_Slides s WITH (NOLOCK)
		WHERE s.IdAppuser = a.IdAppUser
		) sc
END
GO

GRANT EXEC
	ON [dbo].usp_GetActiveAgentsAndBrokers
	TO [crm]
GO

-- ---------------------------------------------------------------------
-- ! This is the point at which the sync starts skipping agents whose carousel is
--   set to BrokerListings. Those carousels are not driven by the agent's own feed,
--   so the service leaves them alone entirely.
--
--   Every row defaults to AgentListings, so on first deployment nothing is skipped.
--   It only takes effect once agents start switching source in the UI. Worth a look
--   before each run in the early days:
--
--     SELECT ListingSource, COUNT(*) AS Carousels
--     FROM AgentWebsiteMediaCarousel_DisplayOption
--     GROUP BY ListingSource;
-- ---------------------------------------------------------------------

-- ---------------------------------------------------------------------
-- Verification
-- ---------------------------------------------------------------------

-- 1. Shape and volume
EXEC usp_GetActiveAgentsAndBrokers;

-- 2. ContextAccounts must be populated now - a table full of NULLs means the
--    subquery is still pointing at the wrong table or column.
--    Expect FALSE for the ratio to be near zero.
/*
SELECT COUNT(*) AS TotalRows,
	SUM(CASE WHEN ContextAccounts IS NULL THEN 1 ELSE 0 END) AS NullContextAccounts
FROM (SELECT ContextAccounts FROM OPENROWSET('SQLNCLI', 'Server=.;Trusted_Connection=yes;',
	'EXEC CRM.dbo.usp_GetActiveAgentsAndBrokers')) x;
*/

-- 3. Repeat rows. Expect none: the CROSS APPLY returns one context per user. Any
--    row here means a user appears in both BrokerWebsite_Active and
--    AgentWebsite_Active, which the views should make impossible.
/*
SELECT IdAppUser, COUNT(*) AS Rows
FROM (SELECT IdAppUser FROM OPENROWSET('SQLNCLI', 'Server=.;Trusted_Connection=yes;',
	'EXEC CRM.dbo.usp_GetActiveAgentsAndBrokers')) x
GROUP BY IdAppUser
HAVING COUNT(*) > 1;
*/

-- (OPENROWSET needs ad hoc distributed queries enabled. Simpler alternative:
--  INSERT the result into a #temp table with the same column list and query that.)
