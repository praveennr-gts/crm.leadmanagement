SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_UpdateCalendarExternalSyncId') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateCalendarExternalSyncId
GO

CREATE PROCEDURE [dbo].[usp_CRM_UpdateCalendarExternalSyncId] @IdCalendarEvent INT
	,@ExternalSyncId VARCHAR(500) = NULL
	,@AuthenticationToken VARCHAR(500) = NULL
	,@SyncProviderType INT = 1
AS
BEGIN
	--------------------------------------
	-- Update Contact
	--------------------------------------
	IF(EXISTS(SELECT * FROM Calendar_ExternalSync WHERE IdCalendar = @IdCalendarEvent AND SyncProviderType = @SyncProviderType))
	BEGIN
		UPDATE dbo.Calendar_ExternalSync
		SET ExternalSyncId = ISNULL(@ExternalSyncId, ExternalSyncId)
		WHERE IdCalendar = @IdCalendarEvent
			AND SyncProviderType = @SyncProviderType
	END
	ELSE 
	BEGIN
		INSERT INTO Calendar_ExternalSync (
			IdCalendar
			,ExternalSyncId
			,SyncProviderType)
		SELECT @IdCalendarEvent
			,ISNULL(@ExternalSyncId, '')
			,@SyncProviderType
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateCalendarExternalSyncId
	TO [crm]