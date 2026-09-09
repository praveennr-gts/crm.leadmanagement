-- =====================================================================
-- Media Carousel sync - audit trail
--
-- One row per automated action. This is the answer to "why did my carousel
-- change overnight" and the first thing support should be pointed at.
-- =====================================================================

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'MediaCarouselSyncAudit')
BEGIN
	CREATE TABLE MediaCarouselSyncAudit
	(
		Id           BIGINT IDENTITY(1, 1) NOT NULL PRIMARY KEY,
		IdRun        BIGINT        NOT NULL,   -- MediaCarouselSyncRuns.Id
		IdAppUser    INT           NOT NULL,
		IdWebsite    INT           NOT NULL,
		IsAgent      BIT           NOT NULL,
		ActionType   VARCHAR(40)   NOT NULL,
		IdListing    VARCHAR(50)   NULL,
		IdSlide      INT           NULL,
		Details      NVARCHAR(500) NULL,
		CreatedAtUtc DATETIME2     NOT NULL
	);

	-- "what happened to this agent's carousel"
	CREATE INDEX IX_MCSA_AppUser_Created
		ON MediaCarouselSyncAudit(IdAppUser, CreatedAtUtc DESC);

	-- "what happened to this brokerage's carousel"
	CREATE INDEX IX_MCSA_Website_Created
		ON MediaCarouselSyncAudit(IdWebsite, CreatedAtUtc DESC);

	-- "what did run 482 do"
	CREATE INDEX IX_MCSA_Run ON MediaCarouselSyncAudit(IdRun);

	-- "show me every fallback this month"
	CREATE INDEX IX_MCSA_Action_Created
		ON MediaCarouselSyncAudit(ActionType, CreatedAtUtc DESC);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.types WHERE name = 'MediaCarouselSyncAuditTVP' AND is_table_type = 1)
BEGIN
	CREATE TYPE dbo.MediaCarouselSyncAuditTVP AS TABLE
	(
		IdRun        BIGINT        NOT NULL,
		IdAppUser    INT           NOT NULL,
		IdWebsite    INT           NOT NULL,
		IsAgent      BIT           NOT NULL,
		ActionType   VARCHAR(40)   NOT NULL,
		IdListing    VARCHAR(50)   NULL,
		IdSlide      INT           NULL,
		Details      NVARCHAR(500) NULL,
		CreatedAtUtc DATETIME2     NOT NULL
	);
END
GO

IF OBJECT_ID('usp_CRM_MediaCarouselSync_SaveAuditEntries', 'P') IS NOT NULL
	DROP PROCEDURE usp_CRM_MediaCarouselSync_SaveAuditEntries;
GO

CREATE PROCEDURE usp_CRM_MediaCarouselSync_SaveAuditEntries
	@Entries dbo.MediaCarouselSyncAuditTVP READONLY
AS
BEGIN
	SET NOCOUNT ON;

	-- Idempotent by construction: an audit row is only produced when a write
	-- actually changed something, so a re-run that finds nothing to do writes
	-- nothing here either.
	INSERT INTO MediaCarouselSyncAudit
		(IdRun, IdAppUser, IdWebsite, IsAgent, ActionType, IdListing, IdSlide, Details, CreatedAtUtc)
	SELECT IdRun, IdAppUser, IdWebsite, IsAgent, ActionType, IdListing, IdSlide, Details, CreatedAtUtc
	FROM @Entries;
END
GO

GRANT EXEC ON [dbo].usp_CRM_MediaCarouselSync_SaveAuditEntries TO [crm]
GO
