-- =====================================================================
-- 12b - BrokerWebsite_Active and AgentWebsite_Active, as views
--
-- usp_GetActiveAgentsAndBrokers (script 13) reads these to decide which users
-- the nightly sync processes. On dev they exist as two-column TABLES
-- (IdAppUser, IdWebsite), created by hand, never scripted, referenced by nothing
-- else - and EMPTY. The driver query has never run against a populated one.
--
-- A table that nothing fills is a list that freezes on day one. These are views
-- instead: same names, same two columns, so script 13 needs no change, and the
-- set of users is recomputed on every read.
--
-- WHAT "ACTIVE" MEANS HERE
--
--   A user counts as active for the sync when they have a Media Carousel to
--   maintain - a display option row, or at least one slide. That is the most
--   conservative reading available: the sync's job is to keep existing carousels
--   in step with the feed, and a user with no carousel has nothing to reconcile.
--
--   The alternative - every active user with a website - would have the sync
--   build carousels for people who never set one up, via the brokerage fallback.
--   That may well be wanted eventually, but it is a product decision, and it is
--   one predicate in each view when someone makes it.
--
-- IdWebsite is resolved through Cache_ParentAccounts + AppUser_Contexts, the same
-- join the slide, display option and snapshot procedures use. That is what makes
-- check 7 in script 00 pass by construction: there is now only one way to get
-- from a user to a website anywhere in this feature.
--
-- ! RecordType: 2 = agent, taken from the existing usp_GetActiveAgentsAndBrokers.
--   Brokers are read as "not an agent". If AppUser_Contexts has other record
--   types that should NOT be treated as brokerage users, tighten the broker view
--   to the broker value. Extra rows are harmless to the sync - it processes one
--   user per IdWebsite and skips the rest - but they widen the ContextAccounts
--   scoping if one of them is picked.
--
-- Safe to re-run. No downtime.
-- =====================================================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- ---------------------------------------------------------------------
-- Clear the hand-made tables where they exist (dev). Views cannot be created
-- over an object of the same name, and the tables hold nothing worth keeping.
-- ---------------------------------------------------------------------

IF EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('dbo.BrokerWebsite_Active') AND type = 'U')
BEGIN
	DROP TABLE dbo.BrokerWebsite_Active;
	PRINT 'Dropped table dbo.BrokerWebsite_Active (empty, unscripted) - replaced by a view below.';
END
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('dbo.AgentWebsite_Active') AND type = 'U')
BEGIN
	DROP TABLE dbo.AgentWebsite_Active;
	PRINT 'Dropped table dbo.AgentWebsite_Active (empty, unscripted) - replaced by a view below.';
END
GO


-- ---------------------------------------------------------------------
-- Agents with a carousel.
--
-- One row per agent. The website comes from the agent's default context, or
-- their first active one when no default is flagged, so an agent with several
-- contexts still appears exactly once.
-- ---------------------------------------------------------------------

CREATE OR ALTER VIEW dbo.AgentWebsite_Active
AS
SELECT ctx.IdAppUser
	,ctx.IdWebsite
FROM (
	SELECT ac.IdAppUser
		,cp.IdWebsite
		,ROW_NUMBER() OVER (
			PARTITION BY ac.IdAppUser
			ORDER BY ac.IsDefault DESC, ac.IsActive DESC, ac.IdAppUserContext
			) AS ContextRank
	FROM AppUser_Contexts ac WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts cp WITH (NOLOCK)
		ON cp.IdAccountGroup = ac.IdAccountGroup
		AND cp.IdAccount = ac.IdAccount
	WHERE ac.RecordType = 2
		AND ac.IsActive = 1
		AND cp.IdWebsite IS NOT NULL
	) ctx
WHERE ctx.ContextRank = 1
	AND (
		EXISTS (
			SELECT 1
			FROM AgentWebsiteMediaCarousel_DisplayOption d WITH (NOLOCK)
			WHERE d.IdAppuser = ctx.IdAppUser
			)
		OR EXISTS (
			SELECT 1
			FROM AgentWebsiteMediaCarousel_Slides s WITH (NOLOCK)
			WHERE s.IdAppuser = ctx.IdAppUser
			)
		);
GO

GRANT SELECT ON dbo.AgentWebsite_Active TO [crm]
GO


-- ---------------------------------------------------------------------
-- Brokerages with a carousel, via their broker/admin users.
--
-- Broker carousels key on IdWebsite, so the carousel check is per website. Every
-- non-agent user on that website is returned - the sync processes the first one
-- it sees per IdWebsite and skips the rest, and the audit trail records which.
-- ---------------------------------------------------------------------

CREATE OR ALTER VIEW dbo.BrokerWebsite_Active
AS
SELECT ctx.IdAppUser
	,ctx.IdWebsite
FROM (
	SELECT ac.IdAppUser
		,cp.IdWebsite
		,ROW_NUMBER() OVER (
			PARTITION BY ac.IdAppUser
			ORDER BY ac.IsDefault DESC, ac.IsActive DESC, ac.IdAppUserContext
			) AS ContextRank
	FROM AppUser_Contexts ac WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts cp WITH (NOLOCK)
		ON cp.IdAccountGroup = ac.IdAccountGroup
		AND cp.IdAccount = ac.IdAccount
	WHERE ac.RecordType <> 2
		AND ac.IsActive = 1
		AND cp.IdWebsite IS NOT NULL
	) ctx
WHERE ctx.ContextRank = 1
	AND (
		EXISTS (
			SELECT 1
			FROM BrokerWebsiteMediaCarousel_DisplayOption d WITH (NOLOCK)
			WHERE d.IdWebsite = ctx.IdWebsite
				AND d.IdWebsite <> 0          -- row 0 holds system defaults, not a brokerage
			)
		OR EXISTS (
			SELECT 1
			FROM BrokerWebsiteMediaCarousel_Slides s WITH (NOLOCK)
			WHERE s.IdWebsite = ctx.IdWebsite
			)
		);
GO

GRANT SELECT ON dbo.BrokerWebsite_Active TO [crm]
GO


-- ---------------------------------------------------------------------
-- Verify
-- ---------------------------------------------------------------------

-- Both should now be views.
SELECT name, type_desc
FROM sys.objects
WHERE name IN ('BrokerWebsite_Active', 'AgentWebsite_Active')
ORDER BY name;

-- Volume. On staging with 6,777 agent slides and 87,986 broker slides these
-- should be well above zero - a zero here means the predicates are wrong for this
-- environment, and script 13 would return nobody.
SELECT 'AgentWebsite_Active' AS ViewName, COUNT(*) AS Rows, COUNT(DISTINCT IdAppUser) AS DistinctUsers
FROM AgentWebsite_Active
UNION ALL
SELECT 'BrokerWebsite_Active', COUNT(*), COUNT(DISTINCT IdWebsite)
FROM BrokerWebsite_Active;

-- Coverage: carousels that exist but would NOT be synced under this definition.
-- Expect zero for agents. Brokerages listed here have slides but no active
-- non-agent user resolving to their website - worth a look, not a blocker.
SELECT 'agent carousels not covered' AS Gap, COUNT(DISTINCT s.IdAppuser) AS Count
FROM AgentWebsiteMediaCarousel_Slides s
WHERE NOT EXISTS (SELECT 1 FROM AgentWebsite_Active a WHERE a.IdAppUser = s.IdAppuser)
UNION ALL
SELECT 'broker carousels not covered', COUNT(DISTINCT s.IdWebsite)
FROM BrokerWebsiteMediaCarousel_Slides s
WHERE NOT EXISTS (SELECT 1 FROM BrokerWebsite_Active b WHERE b.IdWebsite = s.IdWebsite);
GO
