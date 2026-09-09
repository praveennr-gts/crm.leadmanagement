-- =====================================================================
-- 09b - Run log stored procedures
-- =====================================================================

IF OBJECT_ID('usp_CRM_MediaCarouselSync_StartRun', 'P') IS NOT NULL
	DROP PROCEDURE usp_CRM_MediaCarouselSync_StartRun;
GO

CREATE PROCEDURE usp_CRM_MediaCarouselSync_StartRun
	@TriggerType VARCHAR(20),
	@StartedAt   DATETIME2
AS
BEGIN
	SET NOCOUNT ON;

	INSERT INTO MediaCarouselSyncRuns (StartedAt, Status, TriggerType)
	VALUES (@StartedAt, 'Running', @TriggerType);

	SELECT CAST(SCOPE_IDENTITY() AS BIGINT) AS Id;
END
GO

GRANT EXEC ON [dbo].usp_CRM_MediaCarouselSync_StartRun TO [crm]
GO

IF OBJECT_ID('usp_CRM_MediaCarouselSync_CompleteRun', 'P') IS NOT NULL
	DROP PROCEDURE usp_CRM_MediaCarouselSync_CompleteRun;
GO

CREATE PROCEDURE usp_CRM_MediaCarouselSync_CompleteRun
	@Id                BIGINT,
	@CompletedAt       DATETIME2,
	@Status            VARCHAR(20),
	@UsersProcessed    INT,
	@UsersModified     INT,
	@UsersFailed       INT,
	@UsersSkipped      INT,
	@ModifiedUsersJson NVARCHAR(MAX),
	@FailedUsersJson   NVARCHAR(MAX),
	@ErrorMessage      NVARCHAR(MAX),
	@DurationSeconds   INT
AS
BEGIN
	SET NOCOUNT ON;

	UPDATE MediaCarouselSyncRuns
	SET CompletedAt       = @CompletedAt,
		Status            = @Status,
		UsersProcessed    = @UsersProcessed,
		UsersModified     = @UsersModified,
		UsersFailed       = @UsersFailed,
		UsersSkipped      = @UsersSkipped,
		ModifiedUsersJson = @ModifiedUsersJson,
		FailedUsersJson   = @FailedUsersJson,
		ErrorMessage      = @ErrorMessage,
		DurationSeconds   = @DurationSeconds
	WHERE Id = @Id;
END
GO

GRANT EXEC ON [dbo].usp_CRM_MediaCarouselSync_CompleteRun TO [crm]
GO
