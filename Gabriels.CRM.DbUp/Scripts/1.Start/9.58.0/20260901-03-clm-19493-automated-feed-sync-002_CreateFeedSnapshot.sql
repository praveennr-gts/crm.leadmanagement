-- =====================================================================
-- Media Carousel sync - daily feed snapshots
--
-- Records what the listings feed contained each day. Two jobs use it:
--   * the nightly sync, to decide what is new
--   * CheckNewFeedListings on the broker UI, for the same reason
--
-- Keyed by IdAppUser for agents and by IdWebsite for brokers, because a
-- brokerage carousel is shared by every broker/admin on that website - keying
-- brokers by IdAppUser would move the baseline whenever a different admin
-- happened to be picked up by the run.
-- =====================================================================

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'MediaCarouselFeedSnapshots')
BEGIN
	CREATE TABLE MediaCarouselFeedSnapshots
	(
		Id           BIGINT IDENTITY(1, 1) NOT NULL PRIMARY KEY,
		IdAppUser    INT          NULL,          -- agents
		IdWebsite    INT          NULL,          -- brokers
		IsAgent      BIT          NOT NULL,
		SnapshotDate DATE         NOT NULL,
		IdListing    VARCHAR(50)  NOT NULL,
		CreatedAt    DATETIME2    NOT NULL CONSTRAINT DF_MCFS_CreatedAt DEFAULT (SYSUTCDATETIME())
	);

	CREATE INDEX IX_MCFS_Agent_Date
		ON MediaCarouselFeedSnapshots(IdAppUser, SnapshotDate)
		INCLUDE (IdListing)
		WHERE IsAgent = 1;

	CREATE INDEX IX_MCFS_Broker_Date
		ON MediaCarouselFeedSnapshots(IdWebsite, SnapshotDate)
		INCLUDE (IdListing)
		WHERE IsAgent = 0;

	CREATE INDEX IX_MCFS_SnapshotDate ON MediaCarouselFeedSnapshots(SnapshotDate);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.types WHERE name = 'FeedSnapshotTVP' AND is_table_type = 1)
BEGIN
	CREATE TYPE dbo.FeedSnapshotTVP AS TABLE
	(
		IdListing VARCHAR(50) NOT NULL
	);
END
GO


-- ---------------------------------------------------------------------
-- Resolves a broker's brokerage from their app user id.
--
-- Same join the existing broker Media Carousel procs use, so callers never have
-- to know IdWebsite - which is what stops the wrong id being passed in.
--
-- Uses the same join as usp_CRM_BrokerWebsiteMediaCarousel_GetSlides, _SaveSlides
-- and _GetAutoActivateNewListingSlides. That is deliberate: a snapshot has to be
-- keyed to the same website whose slides are being read and written, and those
-- procedures are what decide which slides that is.
--
-- ? usp_GetActiveAgentsAndBrokers instead takes IdWebsite straight off
--   BrokerWebsite_Active. For every broker the two should agree - worth confirming
--   once, because if they ever differ the service would stamp audit rows with one
--   website and snapshots with another:
--
--     SELECT bwa.IdAppUser, bwa.IdWebsite AS FromActiveView, cpa.IdWebsite AS FromContexts
--     FROM BrokerWebsite_Active bwa
--     OUTER APPLY (
--         SELECT TOP 1 CPA.IdWebsite
--         FROM Cache_ParentAccounts CPA
--         INNER JOIN vw_AppUser_AppUserContexts AUC
--             ON CPA.IdAccountGroup = AUC.IdAccountGroup AND CPA.IdAccount = AUC.IdAccount
--         WHERE AUC.IdAppUser = bwa.IdAppUser
--         ORDER BY CPA.IdWebsite
--     ) cpa
--     WHERE ISNULL(cpa.IdWebsite, -1) <> bwa.IdWebsite;
--
-- TOP 1 with an explicit ORDER BY keeps the result stable if a user resolves to
-- more than one row. NULL rather than 0 when nothing matches: 0 would put every
-- unresolvable broker into one shared bucket and merge their feeds, so the callers
-- raise instead.
-- ---------------------------------------------------------------------
IF OBJECT_ID('usp_CRM_MediaCarouselSync_ResolveIdWebsite', 'P') IS NOT NULL
	DROP PROCEDURE usp_CRM_MediaCarouselSync_ResolveIdWebsite;
GO

CREATE PROCEDURE usp_CRM_MediaCarouselSync_ResolveIdWebsite
	@IdAppUser INT,
	@IdWebsite INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;

	SET @IdWebsite = NULL;

	SELECT TOP 1 @IdWebsite = CPA.IdWebsite
	FROM Cache_ParentAccounts CPA WITH (NOLOCK)
	INNER JOIN vw_AppUser_AppUserContexts AUC WITH (NOLOCK)
		ON CPA.IdAccountGroup = AUC.IdAccountGroup
		AND CPA.IdAccount = AUC.IdAccount
	WHERE AUC.IdAppUser = @IdAppUser
	ORDER BY CPA.IdWebsite;
END
GO

GRANT EXEC ON [dbo].usp_CRM_MediaCarouselSync_ResolveIdWebsite TO [crm]
GO


-- ---------------------------------------------------------------------
-- Latest snapshot on or before today.
--
-- Contract with the DAL:
--   no rows              -> never snapshotted; caller records a baseline and
--                           activates nothing this run
--   one row, NULL value  -> snapshot exists but the feed was empty that day
--   n rows with values   -> the baseline
--
-- The NULL marker row is what separates "feed was empty yesterday" from "we
-- have never seen this user". Without it an empty-feed user stays in first-run
-- mode forever and never auto-activates anything.
--
-- On or before TODAY, not strictly before: a second run on the same day must
-- see what the first one wrote, otherwise the same listings look new twice.
-- ---------------------------------------------------------------------
IF OBJECT_ID('usp_CRM_MediaCarouselSync_GetLatestSnapshot', 'P') IS NOT NULL
	DROP PROCEDURE usp_CRM_MediaCarouselSync_GetLatestSnapshot;
GO

CREATE PROCEDURE usp_CRM_MediaCarouselSync_GetLatestSnapshot
	@IdAppUser    INT,
	@IsAgent      BIT,
	@SnapshotDate DATE
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @IdWebsite INT = NULL;

	IF @IsAgent = 0
	BEGIN
		EXEC usp_CRM_MediaCarouselSync_ResolveIdWebsite @IdAppUser = @IdAppUser, @IdWebsite = @IdWebsite OUTPUT;

		IF @IdWebsite IS NULL
		BEGIN
			RAISERROR ('usp_CRM_MediaCarouselSync_GetLatestSnapshot: could not resolve IdWebsite for IdAppUser %d.', 16, 1, @IdAppUser);
			RETURN;
		END
	END

	DECLARE @LatestDate DATE =
	(
		SELECT MAX(SnapshotDate)
		FROM MediaCarouselFeedSnapshots
		WHERE IsAgent = @IsAgent
			AND SnapshotDate <= @SnapshotDate
			AND ((@IsAgent = 1 AND IdAppUser = @IdAppUser)
				OR (@IsAgent = 0 AND IdWebsite = @IdWebsite))
	);

	IF @LatestDate IS NULL
	BEGIN
		RETURN;
	END

	SELECT IdListing
	FROM MediaCarouselFeedSnapshots
	WHERE IsAgent = @IsAgent
		AND SnapshotDate = @LatestDate
		AND ((@IsAgent = 1 AND IdAppUser = @IdAppUser)
			OR (@IsAgent = 0 AND IdWebsite = @IdWebsite));

	IF @@ROWCOUNT = 0
	BEGIN
		SELECT CAST(NULL AS VARCHAR(50)) AS IdListing;
	END
END
GO

GRANT EXEC ON [dbo].usp_CRM_MediaCarouselSync_GetLatestSnapshot TO [crm]
GO


-- ---------------------------------------------------------------------
-- Write a snapshot. Delete-then-insert, so a same-day re-run replaces the day's
-- rows instead of duplicating them.
-- ---------------------------------------------------------------------
IF OBJECT_ID('usp_CRM_MediaCarouselSync_SaveSnapshot', 'P') IS NOT NULL
	DROP PROCEDURE usp_CRM_MediaCarouselSync_SaveSnapshot;
GO

CREATE PROCEDURE usp_CRM_MediaCarouselSync_SaveSnapshot
	@IdAppUser    INT,
	@IsAgent      BIT,
	@SnapshotDate DATE,
	@IdListings   dbo.FeedSnapshotTVP READONLY
AS
BEGIN
	SET NOCOUNT ON;
	SET XACT_ABORT ON;

	DECLARE @IdWebsite INT = NULL;

	IF @IsAgent = 0
	BEGIN
		EXEC usp_CRM_MediaCarouselSync_ResolveIdWebsite @IdAppUser = @IdAppUser, @IdWebsite = @IdWebsite OUTPUT;

		IF @IdWebsite IS NULL
		BEGIN
			RAISERROR ('usp_CRM_MediaCarouselSync_SaveSnapshot: could not resolve IdWebsite for IdAppUser %d.', 16, 1, @IdAppUser);
			RETURN;
		END
	END

	BEGIN TRANSACTION;

	DELETE FROM MediaCarouselFeedSnapshots
	WHERE IsAgent = @IsAgent
		AND SnapshotDate = @SnapshotDate
		AND ((@IsAgent = 1 AND IdAppUser = @IdAppUser)
			OR (@IsAgent = 0 AND IdWebsite = @IdWebsite));

	INSERT INTO MediaCarouselFeedSnapshots (IdAppUser, IdWebsite, IsAgent, SnapshotDate, IdListing)
	SELECT DISTINCT
		CASE WHEN @IsAgent = 1 THEN @IdAppUser END,
		CASE WHEN @IsAgent = 0 THEN @IdWebsite END,
		@IsAgent,
		@SnapshotDate,
		i.IdListing
	FROM @IdListings i
	WHERE ISNULL(LTRIM(RTRIM(i.IdListing)), '') <> '';

	COMMIT TRANSACTION;
END
GO

GRANT EXEC ON [dbo].usp_CRM_MediaCarouselSync_SaveSnapshot TO [crm]
GO


-- ---------------------------------------------------------------------
-- Retention purge. Only the previous snapshot is needed for correctness; the
-- rest is kept so support can answer "what did the feed look like on Tuesday".
-- Batched to keep the log small and avoid lock escalation.
-- ---------------------------------------------------------------------
IF OBJECT_ID('usp_CRM_MediaCarouselSync_PurgeSnapshots', 'P') IS NOT NULL
	DROP PROCEDURE usp_CRM_MediaCarouselSync_PurgeSnapshots;
GO

CREATE PROCEDURE usp_CRM_MediaCarouselSync_PurgeSnapshots
	@CutoffDate DATE
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Deleted INT = 1;

	WHILE @Deleted > 0
	BEGIN
		DELETE TOP (5000)
		FROM MediaCarouselFeedSnapshots
		WHERE SnapshotDate < @CutoffDate;

		SET @Deleted = @@ROWCOUNT;
	END
END
GO

GRANT EXEC ON [dbo].usp_CRM_MediaCarouselSync_PurgeSnapshots TO [crm]
GO
