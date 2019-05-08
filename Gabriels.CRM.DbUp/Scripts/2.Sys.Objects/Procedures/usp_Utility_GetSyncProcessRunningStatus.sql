SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetSyncProcessRunningStatus') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetSyncProcessRunningStatus
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetSyncProcessRunningStatus] @SyncProcessType INT
AS
BEGIN
	DECLARE @ProcessRunningStatus INT
		,@LastIdSync INT
		,@ProcessStatus INT

	SELECT @LastIdSync = MAX(IdSync)
	FROM SyncProcessRunningStatus WITH (NOLOCK)
	WHERE ProcessType = @SyncProcessType

	SELECT @ProcessStatus = ProcessStatus
	FROM SyncProcessRunningStatus WITH (NOLOCK)
	WHERE IdSync = @LastIdSync

	IF EXISTS (
			SELECT 1
			FROM SyncProcessRunningStatus WITH (NOLOCK)
			WHERE ProcessType = @SyncProcessType
				AND ProcessStatus IN (
					2
					,- 1
					)
				AND IdSync = @LastIdSync
			)
		SET @ProcessRunningStatus = 1
	ELSE
	BEGIN
		IF ((@ProcessStatus IS NULL) OR @ProcessStatus <> 0)
			INSERT INTO SyncProcessRunningStatus (
				ProcessType
				,ProcessName
				,ProcessStartTime
				)
			SELECT @SyncProcessType
				,CASE 
					WHEN @SyncProcessType = 1
						THEN 'Refresh'
					WHEN @SyncProcessType = 2
						THEN 'Create Calendar'
					WHEN @SyncProcessType = 3
						THEN 'Sync Calendar'
					WHEN @SyncProcessType = 4
						THEN 'Create Contact Group'
					WHEN @SyncProcessType = 5
						THEN 'Sync Contact'
					END AS 'ProcessName'
				,Getdate()

		SET @ProcessRunningStatus = 0
	END

	SELECT @ProcessRunningStatus AS 'ProcessRunningStatus'
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_GetSyncProcessRunningStatus
	TO [crm]