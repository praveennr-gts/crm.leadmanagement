-- =====================================================================
-- 09a - Run log table
--
-- One row per execution. Counts live in columns; per-user detail lives in the
-- two JSON columns, and the full blow-by-blow is in MediaCarouselSyncAudit.
-- =====================================================================

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'MediaCarouselSyncRuns')
BEGIN
	CREATE TABLE MediaCarouselSyncRuns
	(
		Id                BIGINT IDENTITY(1, 1) NOT NULL PRIMARY KEY,
		StartedAt         DATETIME2     NOT NULL,
		CompletedAt       DATETIME2     NULL,
		Status            VARCHAR(20)   NOT NULL,   -- Running, Succeeded, PartialSuccess, Failed, Aborted
		TriggerType       VARCHAR(20)   NOT NULL,   -- Scheduled, Manual
		UsersProcessed    INT           NOT NULL CONSTRAINT DF_MCSR_UsersProcessed DEFAULT (0),
		UsersModified     INT           NOT NULL CONSTRAINT DF_MCSR_UsersModified  DEFAULT (0),
		UsersFailed       INT           NOT NULL CONSTRAINT DF_MCSR_UsersFailed    DEFAULT (0),
		UsersSkipped      INT           NOT NULL CONSTRAINT DF_MCSR_UsersSkipped   DEFAULT (0),
		ModifiedUsersJson NVARCHAR(MAX) NULL,
		FailedUsersJson   NVARCHAR(MAX) NULL,
		ErrorMessage      NVARCHAR(MAX) NULL,
		DurationSeconds   INT           NULL
	);

	CREATE INDEX IX_MCSR_StartedAt ON MediaCarouselSyncRuns(StartedAt DESC);
	CREATE INDEX IX_MCSR_Status ON MediaCarouselSyncRuns(Status);
END
GO
